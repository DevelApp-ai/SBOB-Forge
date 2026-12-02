# argv0-anchor-exec

Equivalence: `execs: [(path: /usr/bin/git, args: [/usr/bin/git, ⋯⋯])]` via `execPathPolicy: git -> /usr/bin/git`, no other sections (TDS §5.2 argv0-anchoring: a literal argv[0] with non-constant later args lowers to the anchored zero-or-more wildcard form). Constant argv[0] only — a fully-dynamic argv[0] quarantines and is the negative corpus's job, never a variant here.

Languages: 9 of 11 (csharp, java, python, go, js, ts, c, bash, powershell) — every catalog family with an anchored lowering: `Process.Start` with a dynamic arguments string (csharp), `ProcessBuilder` varargs with a dynamic element (java), `subprocess*` PartialList (python), `exec.Command` varargs (go), `execFile` with a partially-dynamic argv array (js/ts), `execvp` with a plain-variable argv (c), the `git` command word with a dynamic word (bash), the call operator with a dynamic argument (powershell).

Honest exclusions (TDS 14.3 participation model):

- **php**: the exec rules are execTokens — a literal lowers to first-token argv and a non-literal quarantines; there is no anchored form.
- **cpp**: the only cataloged exec surface is shell-mediated (`std::system`/`std::popen` → `/bin/sh -c`); no native `execv*` rule exists (same gap as exec-args).
