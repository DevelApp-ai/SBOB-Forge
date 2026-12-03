# delete-unrepresentable

Equivalence: file deletion has no profile section — the sbob can neither observe nor enforce deletes at the container boundary — so every catalog's delete rule is kind `unrepresentable` (TDS 7.4): the delete site lowers to a coverage row only and never emits a profile entry. The emitted profile carries only the literal append sibling: `opens: [(path: /var/log/app.log, flags: [O_WRONLY, O_CREAT, O_APPEND])]`, no other sections. Each variant's coverage carries exactly one `delete` unrepresentable row; coverage rows never reach the emitted SBoB, so all variants stay byte-identical.

Languages: all 11 (csharp, java, python, go, js, ts, php, powershell, bash, c, cpp) — every catalog has a native delete rule of kind `unrepresentable` (`File.Delete`, `Files.delete`, `os.remove`/`os.Remove`, `fs.unlinkSync`, `unlink`, `Remove-Item`, `rm`, `unlink`, `std::filesystem::remove`).
