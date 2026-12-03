using System;
using System.Globalization;
using System.Linq;

namespace SBOBForge.Core.Model;

/// <summary>
/// The shared DNS-constant normalizer (TDS 7.2 "DNS constants"): every literal
/// host funnels through <see cref="Normalize"/> at the pipeline classification
/// seam (GeneratePipeline.NetEventFromLowered), so no catalog lowering can
/// apply its own case or IDN rules ahead of it — URL-based and host:port-based
/// egress families converge byte-identically (SBOB-Forge #61, TDS 14.3
/// dns-normalization).
///
/// Contract: lowercase (invariant), IDN labels → punycode (IdnMapping with
/// std3 ASCII rules, deterministic), one trailing FQDN dot stripped. Hosts
/// IdnMapping rejects (e.g. underscore labels under std3) degrade to plain
/// lowercasing, never to quarantine — the host is still a constant.
/// </summary>
public static class DnsName
{
    private static readonly IdnMapping Idn = new() { UseStd3AsciiRules = true };

    public static string Normalize(string? host)
    {
        if (string.IsNullOrEmpty(host))
            return host ?? "";
        var trimmed = host.Trim();
        if (trimmed.Length > 1 && trimmed[^1] == '.')
            trimmed = trimmed[..^1];
        if (trimmed.Length == 0)
            return "";
        if (trimmed.All(c => c <= 0x7F))
            return trimmed.ToLowerInvariant();
        try
        {
            return Idn.GetAscii(trimmed).ToLowerInvariant();
        }
        catch (ArgumentException)
        {
            // Unmappable IDN label: keep the constant host lowercased rather
            // than inventing a quarantine tier for net constants.
            return trimmed.ToLowerInvariant();
        }
    }
}
