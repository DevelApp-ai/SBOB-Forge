# udp-egress

Equivalence: `egress: [(dns: syslog.example.com, port: 514, protocol: UDP)]`, no other sections.

Languages: go, c, cpp, bash — the UDP-capable egress APIs of v1:

| Language | SUT form | Catalog rule |
|---|---|---|
| go | `net.Dial("udp", "syslog.example.com:514")` — `udp*` network literal → UDP (TDS 5.2 M3) | `go.net.dial` |
| c | `socket(AF_INET, SOCK_DGRAM, 0)` + hoisted `sin_addr`/`sin_port` + `connect(2)` (SOCK_DGRAM socket-kind hoist, TDS 5.2 M5) | `c.connect` |
| cpp | the same socket-hoist shape (shared CxxParserCore) | `cxx.connect` |
| bash | `nc -u syslog.example.com 514` — literal `-u` flag → UDP | `sh.nc` |

Honest exclusions (no native UDP egress rule in v1, never forced):

- csharp, java — HTTP/socket egress rules are TCP-only
- js, ts — no `dgram` rule
- python — `socket.create_connection`/`http.client` are TCP-only (`UDPServer` is ingress)
- php — `curl` only
- powershell — `TcpClient` only

v1 limitations kept clear of the variants: no IPv6 literals (quarantine), numeric
ports only (C service names quarantine), and no getaddrinfo-based variants (the
resolve call would emit a second egress entry; the SOCK_DGRAM `ai_socktype` hint
shape is covered by the C catalog/parser unit tests instead).
