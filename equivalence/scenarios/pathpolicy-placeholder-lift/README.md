# pathpolicy-placeholder-lift

Equivalence: the classic tier-P path mechanism (TDS 7.3, the pre-#49 half of `pathPolicies`). The SUT opens files under package-root and config-dir placeholder paths, and the shared `sbobforge.json` declares the literal-prefix policies; every language's lifted opens show the same mapped wildcard entries: package root `%PackageRoot%` → `/app/⋯/cache/last.json` `[O_WRONLY, O_CREAT, O_TRUNC]`, config `%ConfigDir%` → `/etc/app/⋯/settings.json` `[O_RDONLY]` (the 7.3 tier table), static flags traveling with the lift.

The third site covers the mode-dependent companion from TDS 7.3/#49: an identifier-path open on a mode-dependent rule (no static flags) lifts through its declared `pathPolicies` row (match `dataPath`, or `$dataPath` in php — the token carries the sigil) to the spec 5.1 star-tail `/*` with `flags: []` — mode unconstrained, because the quarantine site cannot carry flags the rule does not statically own.

The two identifier rows (`caller-data-path` / `caller-data-path-php`) map to the same star-tail entry, so the emitted SBoBs stay byte-identical (provenance ids are not part of the profile).

Languages: 8 (csharp, python, js, ts, go, php, c, cpp) — exactly the languages with a mode-dependent open rule (`File.Open`, `open()`, `fs.openSync`, `os.OpenFile`, `fopen`, `std::fstream`), which the `flags: []` lift requires. Honest exclusions: java, powershell, bash — all their open rules carry static flags, so the mode-dependent lift shape cannot be expressed (their literal-prefix placeholder mapping is proven by the committed example fixtures instead).
