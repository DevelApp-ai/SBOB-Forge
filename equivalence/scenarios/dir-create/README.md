# dir-create

Equivalence: `opens: [(path: /var/lib/app/data, flags: [O_DIRECTORY, O_CREAT])]`, no other sections (TDS §7.2 "directory ops" lowering row).

Languages: 7 of 11 (csharp, java, python, go, php, c, cpp).

Honest exclusions (TDS 14.3 participation model):

- **js / ts**: the JS/TS catalog has no `fs.mkdir*` rule (only readFile/writeFile/appendFile/open families).
- **powershell**: `New-Item -ItemType Directory` is not cataloged (the PowerShell catalog models Get/Set/Add-Content, redirects, exec and net shapes only).
- **bash**: the bash catalog does not model command-word directory creation natively (`mkdir` has no rule; only redir-truncate/append opens, git/curl/wget/nc/ssh and rm/rmdir exist) — same class of gap as the bash open-read exclusion.
