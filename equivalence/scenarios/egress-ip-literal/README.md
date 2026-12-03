# egress-ip-literal

Equivalence: `egress: [(ipAddresses: [203.0.113.10], port: 8080, protocol: TCP)]` — no `dnsNames`, no other sections.

Languages: all 11 (csharp, java, python, go, js, ts, php, powershell, bash, c, cpp) — every catalog has a native egress rule that accepts an IPv4 literal, and both egress families (URL-based and host:port-based) converge to the identical `ipAddresses` entry at the pipeline's dns/ip classification seam:

| Language | SUT form | Catalog rule |
|---|---|---|
| go | `net.Dial("tcp", "203.0.113.10:8080")` | `go.net.dial` |
| csharp | `HttpClient.GetStringAsync("http://203.0.113.10:8080/status")` | `dotnet.http.getstringasync` |
| java | `new Socket("203.0.113.10", 8080)` | `java.net.socket` |
| python | `socket.create_connection(("203.0.113.10", 8080))` | `py.socket.create_connection` |
| js | `fetch("http://203.0.113.10:8080/status")` | `js.fetch` |
| ts | `http.get("http://203.0.113.10:8080/status")` | `js.http.get` |
| php | `curl_init("http://203.0.113.10:8080/status")` | `php.curl-init` |
| powershell | `Invoke-WebRequest -Uri "http://203.0.113.10:8080/status"` | `ps.invoke-webrequest` |
| bash | `nc 203.0.113.10 8080` | `sh.nc` |
| c | `getaddrinfo("203.0.113.10", "8080", &hints, &res)` | `c.getaddrinfo` |
| cpp | `tcp::resolver.resolve("203.0.113.10", "8080")` | `cxx.asio-resolve` |

No exclusions for this scenario. The scenario IP is a documentation-range
address (TEST-NET-3, RFC 5737) — public-lane content-gate clean by design.

Contrast with https-egress (DNS-shaped): together the two scenarios pin the
dns/ip split from both sides, so adapter drift in the classification cannot
hide behind either shape.

v1 limitation (kept clear of the variants by design): IPv6 literals quarantine
per TDS 5.2 — an honest gap, negative-corpus material; no IPv6 variants here.
