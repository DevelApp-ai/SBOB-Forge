# mock-egress-shadow

Equivalence: the SUT's egress-capable dependency is fully injected (interface/parameter — no catalog-recognized egress call site exists in the SUT), and the test replaces it with a framework mock. Nothing emits egress: the profile carries only the literal exec sibling: `execs: [(path: /usr/bin/git, args: [/usr/bin/git, status])]`, no other sections. The mock-framework API inside the enabled test entry never lowers; the M7 classifier (TDS 7.4) reports it as a mock-shadowed coverage warning instead of harness noise — exactly one row per variant, `kind` = the framework (nsubstitute, mockito, unittest.mock, gomock, jest, vitest, phpunit, pester). Coverage rows never reach the emitted SBoB, so all variants stay byte-identical.

Languages: 8 of 11 (csharp, java, python, go, js, ts, php, powershell) — every language with a mock-framework arm in `MockShadowClassifier`. The dependency is injected as an interface/constructor or function parameter; the PowerShell variant receives the fetched payload as a parameter (the parser has no member-call arm on variables, so the SUT never dereferences the client in-file) — either way no catalog-recognized egress call site exists in the SUT.

Honest notes (TDS 14.3):

- **c / cpp / bash**: excluded — their ecosystems have no mock-framework arm in `MockShadowClassifier` (CSharp/Java/Python/Go/TypeScript/Php/PowerShell only), so the mock-shadowed warning is not expressible there.
