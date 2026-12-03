# exec-path-policy

Equivalence: bare exec names are NEVER resolved against the host PATH (TDS §9) — the committed `execPathPolicy` table is the only lift. The mapped name (`git` → `/usr/bin/git`) emits the identical tier-P exec everywhere: `execs: [(path: /usr/bin/git, args: [/usr/bin/git, status])]`. The unmapped bare name (`helper-tool`) emits NO exec and leaves exactly the tier-Q quarantine row (`bare exec name 'helper-tool' has no execPathPolicy mapping; never resolved against the host PATH`) — the quarantine is not part of the profile, so the emitted SBoBs stay byte-identical across all variants.

Languages: 10 of 11 (csharp, java, python, go, js, ts, php, powershell, bash, c) — every catalog with a native direct-exec rule (same cohort as exec-args / exec-native-argv).

Honest notes (TDS 14.3):

- **cpp**: excluded as in exec-args/exec-native-argv — its only cataloged exec surface is shell-mediated (`std::system`/`std::popen` → `/bin/sh -c`); no native `execv*` rule exists.
- **bash negative site**: the bash catalog recognizes `git` as its only exec command word (`sh.git`); an unrecognized command word is not a catalog candidate at all, so the unmapped-name quarantine cannot be expressed. Bash joins as a positive-only variant (mapped `git status`), and its SBoB is byte-identical to the rest because the §9 quarantine never reaches the profile.
