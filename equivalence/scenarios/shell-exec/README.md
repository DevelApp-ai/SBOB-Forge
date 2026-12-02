# shell-exec

Equivalence: `execs: [(path: /bin/sh, args: [/bin/sh, -c, echo ready])]`, no other sections (TDS §7.2 shell lowering: shell-mediated APIs lower to a fixed `/bin/sh -c <literal command>` exec entry). Constant strings only; non-constant commands are RCE-shaped quarantine sites and belong to the negative corpus.

Languages: 5 of 11 (python, js, ts, c, cpp) — the execShell-family rules: python `os.system`, js/ts `child_process.exec`, c `system()`/`popen`, cpp `std::system`/`std::popen`.

Honest exclusions (TDS 14.3 participation model):

- **php**: `exec`/`shell_exec`/`proc_open`/`popen` are execTokens rules — a literal lowers to literal-first-token argv (`exec "first" [rest…]`), not the `/bin/sh -c` shell form, so it can never be byte-identical here.
- **powershell**: constant `Invoke-Expression` also lowers to literal-first-token argv (TDS 7.2), not `/bin/sh -c`.
- **csharp / go**: only direct-exec rules exist (`Process.Start`, `exec.Command`); no shell-mediated rule is cataloged.
- **java**: `Runtime.exec` is execTokens (literal split into argv); no shell rule.
- **bash**: the bash catalog has no generic command-word rule — only the specific `git`/`curl`/`wget`/`nc`/`ssh` families (direct exec) and redirections; a bash script's own commands are not lowered as `/bin/sh -c`.
