# dns-normalization

Equivalence: `egress: [(dns: xn--bcher-kva.example, port: 443, protocol: TCP)]`, no other sections. The SUT contacts `Bücher.Example` — mixed case (B → b) and an IDN label (bücher → xn--bcher-kva) in one host — and every participating language must emit the same punycode `dnsNames` value, proving no adapter applies its own case or IDN rules ahead of the shared normalizer (TDS 7.2 "DNS constants"; normalization lives at the pipeline classification seam, `GeneratePipeline.NetEventFromLowered` → `DnsName.Normalize`).

Languages: all 11 (csharp, java, python, go, js, ts, php, powershell, bash, c, cpp).
