using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SBOBForge.Cli;
using SBOBForge.Core.Model;
using Xunit;

namespace SBOBForge.Tests;

/// <summary>
/// Cross-language equivalence corpus (TDS 14.3, SBOB-Forge #6; org decision #26):
/// the same behavioral scenario expressed in every language that can natively
/// express it must yield byte-identical emitted SBoBs. This is the strongest
/// guard against language-adapter drift: any divergence in catalogs, parsers or
/// adapters shows up as a behavioral inequality between languages, not just a
/// broken golden.
///
/// Scenarios live in <c>equivalence/scenarios/&lt;scenario&gt;/</c> as per-language
/// mini-repos (<c>&lt;lang&gt;/sut</c> + <c>&lt;lang&gt;/tests</c>) sharing one
/// all-literal <c>sbobforge.json</c> (no policies except execPathPolicy where the
/// scenario requires it). Participation is per scenario: a language joins only
/// when its catalog has a native (non-shell-mediated) rule for the scenario
/// primitive — shell-only idioms (e.g. C++ std::system exec) and missing catalog
/// coverage (e.g. no bash/powershell/php ingress rule) are honest exclusions
/// recorded in each scenario directory's README, never forced into the corpus.
/// </summary>
public class EquivalenceTests
{
    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "SBOBForge.sln")))
            dir = dir.Parent!;
        return dir?.FullName ?? throw new InvalidOperationException("repo root not found (missing SBOBForge.sln)");
    }

    private static string ScenariosRoot() => Path.Combine(FindRepoRoot(), "equivalence", "scenarios");

    /// <summary>Scenario folders in ordinal order, only those with a shared config.</summary>
    public static IEnumerable<object[]> ScenarioNames()
    {
        var root = ScenariosRoot();
        var names = Directory.EnumerateDirectories(root)
            .Where(d => File.Exists(Path.Combine(d, "sbobforge.json")))
            .Select(d => Path.GetFileName(d))
            .OrderBy(n => n, StringComparer.Ordinal)
            .Select(n => new object[] { n });
        Assert.NotEmpty(names);
        return names;
    }

    /// <summary>The language variants of a scenario, ordinal-ordered.</summary>
    private static string[] LanguageDirs(string scenario) =>
        Directory.EnumerateDirectories(Path.Combine(ScenariosRoot(), scenario))
            .Select(Path.GetFileName)
            .Where(n => n is not null)
            .OrderBy(n => n, StringComparer.Ordinal)
            .Cast<string>()
            .ToArray();

    private static void CopyDirectory(string source, string target)
    {
        Directory.CreateDirectory(target);
        foreach (var file in Directory.EnumerateFiles(source))
            File.Copy(file, Path.Combine(target, Path.GetFileName(file)));
        foreach (var dir in Directory.EnumerateDirectories(source))
            CopyDirectory(dir, Path.Combine(target, Path.GetFileName(dir)));
    }

    /// <summary>
    /// Materialize the scenario's per-language mini-repo into a temp root: language
    /// sources + the shared config + the canonical lock (copied from a committed
    /// fixture so the grammar-lock annotation is stable across languages).
    /// </summary>
    private static string Materialize(string scenario, string lang)
    {
        var repo = FindRepoRoot();
        var src = Path.Combine(ScenariosRoot(), scenario, lang);
        var temp = Path.Combine(Path.GetTempPath(), "sbobforge-equiv-" + Guid.NewGuid().ToString("N"));
        CopyDirectory(src, temp);
        File.Copy(Path.Combine(ScenariosRoot(), scenario, "sbobforge.json"), Path.Combine(temp, "sbobforge.json"));
        var lockSource = Path.Combine(repo, "examples", "go-testing-fixture", "sbobforge.lock.json");
        File.Copy(lockSource, Path.Combine(temp, "sbobforge.lock.json"));
        return temp;
    }

    private static GenerationResult Generate(string root) => GeneratePipeline.Run(new GenerationOptions
    {
        RepoRoot = root,
        ConfigPath = Path.Combine(root, "sbobforge.json"),
        LockPath = Path.Combine(root, "sbobforge.lock.json"),
        GeneratorVersion = Program.Version
    });

    private sealed record ScenarioOutput(string Lang, string SbobYaml, BehaviorIr Ir);

    private static List<ScenarioOutput> GenerateAll(string scenario) =>
        LanguageDirs(scenario)
            .Select(lang =>
            {
                var temp = Materialize(scenario, lang);
                try
                {
                    var result = Generate(temp);
                    return new ScenarioOutput(lang, result.SbobYaml, result.Ir);
                }
                finally
                {
                    Directory.Delete(temp, recursive: true);
                }
            })
            .ToList();

    /// <summary>Emitted-section identity: execs (path+args), opens (path+flags), ingress/egress (dns+ips+port+protocol).</summary>
    private static string SectionsOf(BehaviorIr ir) => string.Join("\n",
        ir.Execs.Select(e => $"exec {e.Path} [{string.Join(" ", e.Args)}]"),
        ir.Opens.Select(o => $"open {o.Path} [{string.Join(" ", o.Flags)}]"),
        ir.Ingress.Select(n => $"in {n.DnsName} [{string.Join(" ", n.IpAddresses)}] {n.Port} {n.Protocol}"),
        ir.Egress.Select(n => $"out {n.DnsName} [{string.Join(" ", n.IpAddresses)}] {n.Port} {n.Protocol}"));

    [Theory]
    [MemberData(nameof(ScenarioNames))]
    public void AllLanguagesEmitByteIdenticalSbobs(string scenario)
    {
        var outputs = GenerateAll(scenario);
        Assert.True(outputs.Count >= 2, $"{scenario}: at least two language variants required");

        var baseline = outputs[0];
        foreach (var output in outputs.Skip(1))
        {
            Assert.True(string.Equals(baseline.SbobYaml, output.SbobYaml, StringComparison.Ordinal),
                $"{scenario}: {output.Lang} emitted a different SBoB than {baseline.Lang}\n" +
                $"--- {baseline.Lang} ---\n{baseline.SbobYaml}\n--- {output.Lang} ---\n{output.SbobYaml}");
        }
    }

    [Theory]
    [MemberData(nameof(ScenarioNames))]
    public void SectionsMatchTheScenarioContract(string scenario)
    {
        foreach (var output in GenerateAll(scenario))
        {
            var ir = output.Ir;
            switch (scenario)
            {
                case "dir-create":
                    // TDS 7.2 "directory ops" lowering row: the canonical directory-creation
                    // API of each participating language lowers to one O_DIRECTORY|O_CREAT
                    // open on the literal directory path. Honest exclusions (no native
                    // catalog rule): js/ts (no fs.mkdir* rule), powershell (New-Item not
                    // cataloged), bash (no command-word directory rule) — see the scenario
                    // README.
                    AssertExpected(ir, opens: (path: "/var/lib/app/data", flags: new[] { "O_DIRECTORY", "O_CREAT" }));
                    break;
                case "open-read":
                    AssertExpected(ir, opens: (path: "/etc/app/config.json", flags: new[] { "O_RDONLY" }));
                    Assert.Empty(ir.Coverage.Quarantined);
                    break;
                case "open-rw":
                    // TDS 7.2 "read-write" lowering row: each language's modal read-write
                    // open form lowers to a bare O_RDWR on the literal path — FileMode.Open
                    // (csharp), "r+" mode strings (js/ts/python/php), os.O_RDWR (go),
                    // O_RDWR (c), std::ios::in|std::ios::out (cpp). Honest exclusions:
                    // java (no RandomAccessFile/NIO read-write rule), powershell and bash
                    // (no read-write mode switch) — see the scenario README.
                    AssertExpected(ir, opens: (path: "/var/lib/app/session.db", flags: new[] { "O_RDWR" }));
                    break;
                case "open-append":
                    AssertExpected(ir, opens: (path: "/var/log/app.log", flags: new[] { "O_WRONLY", "O_CREAT", "O_APPEND" }));
                    break;
                case "open-write-truncate":
                    AssertExpected(ir, opens: (path: "/var/lib/app/cache.json", flags: new[] { "O_WRONLY", "O_CREAT", "O_TRUNC" }));
                    break;
                case "exec-args":
                    var exec = Assert.Single(ir.Execs);
                    Assert.Equal("/usr/bin/git", exec.Path);
                    Assert.Equal(new[] { "/usr/bin/git", "status" }, exec.Args);
                    Assert.Empty(ir.Opens);
                    Assert.Empty(ir.Egress);
                    Assert.Empty(ir.Ingress);
                    break;
                case "exec-native-argv":
                    // The exec-args complement with the C-native execv* exact-argv mask
                    // as the canonical shape (TDS 5.2 M5): fully-literal argv keeps
                    // exact args, no wildcards. Direct-exec families only — cpp's
                    // shell-mediated exec surface stays out (the exec-args cpp
                    // exclusion in reverse). php joins: its literal command split
                    // yields the same exact argv.
                    var nativeExec = Assert.Single(ir.Execs);
                    Assert.Equal("/usr/bin/git", nativeExec.Path);
                    Assert.Equal(new[] { "/usr/bin/git", "fetch" }, nativeExec.Args);
                    Assert.Empty(ir.Opens);
                    Assert.Empty(ir.Egress);
                    Assert.Empty(ir.Ingress);
                    break;
                case "argv0-anchor-exec":
                    // TDS 5.2 argv0-anchoring: a literal argv[0] with non-constant
                    // later args lowers to the anchored zero-or-more wildcard form
                    // [argv0, ⋯⋯], with the bare name resolved through execPathPolicy
                    // (never the host PATH). Fully-dynamic argv[0] quarantines — the
                    // negative corpus's job, never a variant. Anchored families:
                    // Process.Start (csharp), ProcessBuilder (java), subprocess*
                    // PartialList (python), exec.Command (go), execFile (js/ts),
                    // execvp plain-argv (c), the git command word (bash), the call
                    // operator (powershell). Honest exclusions: php (execTokens has
                    // no anchored form), cpp (shell-mediated exec only) — scenario README.
                    var anchored = Assert.Single(ir.Execs);
                    Assert.Equal("/usr/bin/git", anchored.Path);
                    Assert.Equal(new[] { "/usr/bin/git", "\u22EF\u22EF" }, anchored.Args);
                    Assert.Empty(ir.Opens);
                    Assert.Empty(ir.Egress);
                    Assert.Empty(ir.Ingress);
                    break;
                case "shell-exec":
                    // TDS 7.2 shell lowering: shell-mediated APIs lower to a fixed
                    // /bin/sh -c <literal command> exec entry (the execShell rule family:
                    // python os.system, js/ts child_process.exec, c system/popen,
                    // cpp std::system). Honest exclusions: php/powershell/java lower
                    // literals to first-token argv (execTokens), csharp/go have only
                    // direct-exec rules, bash has no generic command rule — see the
                    // scenario README. Constant strings only: dynamic commands are
                    // RCE-shaped quarantine sites, the negative corpus's job.
                    var shellExec = Assert.Single(ir.Execs);
                    Assert.Equal("/bin/sh", shellExec.Path);
                    Assert.Equal(new[] { "/bin/sh", "-c", "echo ready" }, shellExec.Args);
                    Assert.Empty(ir.Opens);
                    Assert.Empty(ir.Egress);
                    Assert.Empty(ir.Ingress);
                    break;
                case "https-egress":
                    Assert.Empty(ir.Execs);
                    Assert.Empty(ir.Opens);
                    Assert.Empty(ir.Ingress);
                    var egress = Assert.Single(ir.Egress);
                    Assert.Equal("api.example.com", egress.DnsName);
                    Assert.Equal(443, egress.Port);
                    Assert.Equal("TCP", egress.Protocol);
                    break;
                case "listen-ingress":
                    Assert.Empty(ir.Execs);
                    Assert.Empty(ir.Opens);
                    Assert.Empty(ir.Egress);
                    var ingress = Assert.Single(ir.Ingress);
                    Assert.Equal(8080, ingress.Port);
                    Assert.Equal("TCP", ingress.Protocol);
                    break;
                case "udp-egress":
                    // TDS 5.2/7.2: UDP-capable egress APIs keep protocol: UDP —
                    // net.Dial("udp", host:port) (go), the SOCK_DGRAM socket-kind
                    // hoist on connect(2) (c/cpp), nc -u (bash). Honest exclusions
                    // (no native UDP egress rule in v1): csharp, java, js, ts,
                    // python, php, powershell — see the scenario README.
                    Assert.Empty(ir.Execs);
                    Assert.Empty(ir.Opens);
                    Assert.Empty(ir.Ingress);
                    var udp = Assert.Single(ir.Egress);
                    Assert.Equal("syslog.example.com", udp.DnsName);
                    Assert.Equal(514, udp.Port);
                    Assert.Equal("UDP", udp.Protocol);
                    Assert.Empty(ir.Coverage.Quarantined);
                    break;
                case "egress-ip-literal":
                    // TDS 5.2/14.3: an IPv4-literal destination lands in
                    // ipAddresses with NO dnsNames — uniform across every
                    // catalog's egress family (URL-based and host:port-based
                    // lowerings converge at the pipeline classification seam).
                    // Contrasts with https-egress (DNS-shaped) so drift in the
                    // ip-vs-dns split cannot hide. All 11 languages participate.
                    // IPv6 literals quarantine in v1 (negative-corpus material).
                    Assert.Empty(ir.Execs);
                    Assert.Empty(ir.Opens);
                    Assert.Empty(ir.Ingress);
                    var ip = Assert.Single(ir.Egress);
                    Assert.Equal("", ip.DnsName);
                    Assert.Equal(new[] { "203.0.113.10" }, ip.IpAddresses);
                    Assert.Equal(8080, ip.Port);
                    Assert.Equal("TCP", ip.Protocol);
                    Assert.Empty(ir.Coverage.Quarantined);
                    break;
                case "dns-normalization":
                    // TDS 7.2 "DNS constants": mixed case + IDN host (Bücher.Example)
                    // converges at the shared pipeline normalizer — lowercase
                    // invariant, IDN → punycode, FQDN trailing dot stripped — so
                    // no catalog's own case or IDN rules can leak into dnsNames.
                    // The https-egress cohort participates in full: URL-based and
                    // host:port-based lowerings meet at NetEventFromLowered.
                    Assert.Empty(ir.Execs);
                    Assert.Empty(ir.Opens);
                    Assert.Empty(ir.Ingress);
                    var dns = Assert.Single(ir.Egress);
                    Assert.Equal("xn--bcher-kva.example", dns.DnsName);
                    Assert.Empty(dns.IpAddresses);
                    Assert.Equal(443, dns.Port);
                    Assert.Equal("TCP", dns.Protocol);
                    Assert.Empty(ir.Coverage.Quarantined);
                    break;
                case "netpolicy-egress-lift":
                    // TDS 7.3 #49 netPolicies half: an identifier-valued Connect
                    // destination lifts through the declared netPolicies row to
                    // the spec 5.7 any-peer entry (ipAddresses: ["*"], no
                    // dnsNames, no port — bare ⋯ never lands in dnsNames per the
                    // spec 5.8 conformance mapping) at tier P with the policy id
                    // as the provenance rule. The sibling literal egress keeps
                    // the profile from section-shadowing (the
                    // dynamic-open-quarantine pairing). All 11 languages lift:
                    // every catalog's native Connect lowering passes the
                    // identifier into the quarantine candidate.
                    Assert.Empty(ir.Execs);
                    Assert.Empty(ir.Opens);
                    Assert.Empty(ir.Ingress);
                    Assert.Equal(2, ir.Egress.Count);
                    var anyPeer = Assert.Single(ir.Egress, n => n.IpAddresses.Contains("*"));
                    Assert.Equal("", anyPeer.DnsName);
                    Assert.Null(anyPeer.Port);
                    Assert.Equal("TCP", anyPeer.Protocol);
                    Assert.Equal(ResolutionTier.Pattern, anyPeer.Tier);
                    // The policy declares the identifier exactly as the quarantine
                    // site holds it: bare "targetUrl" everywhere, "$targetUrl" in
                    // bash (the shell variable token carries the sigil). Bash
                    // attaches one provenance row per attribution path
                    // (SUT-site + test-site), so assert over all rows.
                    Assert.NotEmpty(anyPeer.Provenance);
                    Assert.All(anyPeer.Provenance, p =>
                    {
                        Assert.Equal(ResolutionTier.Pattern, p.Tier);
                        Assert.Contains(p.CatalogRuleId,
                            new[] { "relay-destination-url", "relay-destination-url-shell" });
                    });
                    var literalEgress = Assert.Single(ir.Egress, n => n.DnsName.Length > 0);
                    Assert.Equal("api.example.com", literalEgress.DnsName);
                    Assert.Equal(443, literalEgress.Port);
                    Assert.Equal("TCP", literalEgress.Protocol);
                    Assert.Equal(ResolutionTier.Literal, literalEgress.Tier);
                    Assert.Empty(ir.Coverage.Quarantined);
                    break;
                case "pathpolicy-placeholder-lift":
                    // TDS 7.3 tier P, the pre-#49 placeholder half of pathPolicies:
                    // literal paths under declared placeholders map to wildcard
                    // emissions (package root → /app/⋯, config → /etc/app/⋯ per
                    // the tier table) with the static flags traveling. The third
                    // site is the mode-dependent companion (#49/TDS 7.3): an
                    // identifier-path open on a mode-dependent rule lifts through
                    // its declared pathPolicies row to the spec 5.1 star-tail /*
                    // with flags: [] (mode unconstrained — the rule has no static
                    // flags). Participating: the 8 languages with a mode-dependent
                    // open rule; java/powershell/bash are honest exclusions.
                    Assert.Empty(ir.Execs);
                    Assert.Empty(ir.Egress);
                    Assert.Empty(ir.Ingress);
                    Assert.Equal(3, ir.Opens.Count);
                    Assert.Contains(ir.Opens, o => o.Path == "/app/⋯/cache/last.json"
                        && o.Flags.SequenceEqual(new[] { "O_WRONLY", "O_CREAT", "O_TRUNC" })
                        && o.Tier == ResolutionTier.Pattern);
                    Assert.Contains(ir.Opens, o => o.Path == "/etc/app/⋯/settings.json"
                        && o.Flags.SequenceEqual(new[] { "O_RDONLY" })
                        && o.Tier == ResolutionTier.Pattern);
                    var starTail = Assert.Single(ir.Opens, o => o.Path == "/*");
                    Assert.Empty(starTail.Flags);
                    Assert.Equal(ResolutionTier.Pattern, starTail.Tier);
                    Assert.NotEmpty(starTail.Provenance);
                    // The identifier is spelled as the quarantine site holds it:
                    // bare "dataPath", but "$dataPath" in php (the token carries
                    // the sigil) — two policy ids, same star-tail entry.
                    Assert.All(starTail.Provenance, p => Assert.Contains(p.CatalogRuleId,
                        new[] { "caller-data-path", "caller-data-path-php" }));
                    Assert.Empty(ir.Coverage.Quarantined);
                    break;
                case "exec-path-policy":
                    // TDS §9: bare exec names are never resolved against the
                    // host PATH — the committed execPathPolicy table is the only
                    // lift. The mapped name (git → /usr/bin/git) emits the same
                    // tier-P exec everywhere; the unmapped bare name
                    // (helper-tool) emits NO exec and leaves only the tier-Q
                    // §9 quarantine row, which never reaches the profile, so
                    // the SBoBs stay byte-identical. Bash is the positive-only
                    // variant: its catalog recognizes `git` as the only exec
                    // command word, so the negative site is not expressible.
                    Assert.Empty(ir.Opens);
                    Assert.Empty(ir.Egress);
                    Assert.Empty(ir.Ingress);
                    var mapped = Assert.Single(ir.Execs);
                    Assert.Equal("/usr/bin/git", mapped.Path);
                    Assert.Equal(new[] { "/usr/bin/git", "status" }, mapped.Args);
                    // Tier: Pattern where the bare name lifts through the
                    // policy; the C-native exact-argv mask anchors argv[0] to
                    // the absolute path, so c is Literal by design (#58 shape).
                    Assert.Contains(mapped.Tier, new[] { ResolutionTier.Pattern, ResolutionTier.Literal });
                    if (output.Lang == "bash")
                    {
                        Assert.Empty(ir.Coverage.Quarantined);
                    }
                    else
                    {
                        Assert.NotEmpty(ir.Coverage.Quarantined);
                        Assert.All(ir.Coverage.Quarantined, q =>
                        {
                            Assert.Equal(BehaviorPrimitive.Exec, q.Primitive);
                            Assert.Contains("helper-tool", q.Reason);
                            Assert.Contains("execPathPolicy", q.Reason);
                        });
                    }
                    break;
                case "delete-unrepresentable":
                    // TDS 7.4: file deletion has no profile section — the sbob can
                    // neither observe nor enforce deletes at the container
                    // boundary — so the delete site lowers to kind
                    // "unrepresentable" and surfaces only as a coverage row,
                    // never a profile entry. The literal append sibling is the
                    // only emitted behavior; coverage rows never reach the
                    // emitted SBoB, so all variants stay byte-identical.
                    Assert.Empty(ir.Execs);
                    Assert.Empty(ir.Egress);
                    Assert.Empty(ir.Ingress);
                    var logOpen = Assert.Single(ir.Opens);
                    Assert.Equal("/var/log/app.log", logOpen.Path);
                    Assert.Equal(new[] { "O_WRONLY", "O_CREAT", "O_APPEND" }, logOpen.Flags);
                    Assert.Empty(ir.Coverage.Quarantined);
                    // Bash attributes the same delete site twice (SUT + test
                    // provenance, the #62 bash double-attribution shape), so
                    // the row count is per-language there — assert the rows,
                    // not the count.
                    Assert.NotEmpty(ir.Coverage.Unrepresentable);
                    Assert.All(ir.Coverage.Unrepresentable, u => Assert.Equal("delete", u.Primitive));
                    break;
                case "mock-egress-shadow":
                    // TDS 7.4: the SUT's egress-capable dependency is fully
                    // injected, so no catalog rule fires in the SUT and nothing
                    // emits egress; the test replaces the dependency with a
                    // framework mock whose API never lowers, which the M7
                    // classifier reports as a mock-shadowed coverage warning
                    // instead of harness noise. The literal exec sibling keeps
                    // the profile exercised and identical everywhere; the
                    // coverage row never reaches the emitted SBoB.
                    Assert.Empty(ir.Opens);
                    Assert.Empty(ir.Egress);
                    Assert.Empty(ir.Ingress);
                    Assert.Empty(ir.Coverage.Quarantined);
                    Assert.Empty(ir.Coverage.Unrepresentable);
                    var statusRun = Assert.Single(ir.Execs);
                    Assert.Equal("/usr/bin/git", statusRun.Path);
                    Assert.Equal(new[] { "/usr/bin/git", "status" }, statusRun.Args);
                    var expectedMockKind = output.Lang switch
                    {
                        "csharp" => "nsubstitute",
                        "java" => "mockito",
                        "python" => "unittest.mock",
                        "go" => "gomock",
                        "js" => "jest",
                        "ts" => "vitest",
                        "php" => "phpunit",
                        "powershell" => "pester",
                        _ => throw new InvalidOperationException($"unexpected mock-egress-shadow language: {output.Lang}")
                    };
                    var shadowed = Assert.Single(ir.Coverage.MockShadowed);
                    Assert.Equal(expectedMockKind, shadowed.Kind);
                    break;
                case "dynamic-open-quarantine":
                    // The interpolated/identifier path must fail closed identically: no
                    // emitted open for it in any language, exactly one quarantined Open
                    // candidate (TDS 7.3 tier Q), while the sibling literal open lifts
                    // normally (otherwise the emitter fail-closes an all-quarantine
                    // profile, SBOB-Forge #49).
                    AssertExpected(ir,
                        opens: (path: "/var/log/app.log", flags: new[] { "O_WRONLY", "O_CREAT", "O_APPEND" }));
                    Assert.NotEmpty(ir.Coverage.Quarantined);
                    Assert.All(ir.Coverage.Quarantined, x => Assert.Equal(BehaviorPrimitive.Open, x.Primitive));
                    Assert.Contains(ir.Coverage.Quarantined, x => x.TestId.Length > 0);
                    break;
                default:
                    Assert.Fail($"unknown scenario contract: {scenario}");
                    break;
            }
        }
    }

    private static void AssertExpected(BehaviorIr ir, (string path, string[] flags)? opens = null)
    {
        Assert.Empty(ir.Execs);
        Assert.Empty(ir.Egress);
        Assert.Empty(ir.Ingress);
        Assert.Empty(ir.Coverage.Unrepresentable);
        if (opens is { } expected)
        {
            var open = Assert.Single(ir.Opens);
            Assert.Equal(expected.path, open.Path);
            Assert.Equal(expected.flags, open.Flags);
        }
        else
        {
            Assert.Empty(ir.Opens);
        }
    }
}
