import * as http from "http";

export function fetchPeerStatus(): void {
  http.get("http://203.0.113.10:8080/status");
}
