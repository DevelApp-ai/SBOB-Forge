# exec-native-argv

Equivalence: `execs: [(path: /usr/bin/git, args: [/usr/bin/git, fetch])]` via `execPathPolicy: git -> /usr/bin/git`, no other sections — the exec-args complement with the C-native `execv*` fully-literal argv mask as the canonical shape (TDS §5.2 M5: fully-literal argv keeps exact args, no wildcards).

Languages: 10 of 11 (c, csharp, java, python, go, js, ts, php, bash, powershell) — every catalog with a native direct-exec rule: c `execvp` exact-argv mask (canonical), csharp `Process.Start`, java `ProcessBuilder`, python `subprocess.run` literal list, go `exec.Command`, js/ts `execFile` literal argv, php literal `exec` (the literal split yields the same exact argv), bash command word, powershell call operator.

Honest exclusion (TDS 14.3):

- **cpp**: its only cataloged exec surface is shell-mediated (`std::system`/`std::popen` → `/bin/sh -c`); there is no native `execv*` rule, so it cannot join this direct-exec lane either (the exec-args cpp exclusion in reverse). A native `execv*`/`posix_spawn` rule would admit it here.
