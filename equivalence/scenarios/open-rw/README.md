# open-rw

Equivalence: `opens: [(path: /var/lib/app/session.db, flags: [O_RDWR])]`, no other sections (TDS §7.2 "read-write" lowering row; empty sections are omitted per spec 5.4 NULL semantics).

Languages: 8 of 11 (csharp, js, ts, python, php, go, c, cpp).

Honest exclusions (TDS 14.3 participation model):

- **java**: the java catalog has no read-write rule — `RandomAccessFile("rw")` and the NIO `StandardOpenOption.READ+WRITE` channel shapes are not cataloged (only O_RDONLY readers and the appendable/truncate writers exist).
- **powershell**: the PowerShell catalog models no read-write mode switch (Get/Set/Add-Content are one-directional).
- **bash**: the bash catalog has no read-write redirection or command rule (only `>` and `>>` open flags exist).
