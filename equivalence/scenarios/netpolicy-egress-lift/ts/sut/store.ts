import * as https from "https";

export function relay(targetUrl: string): void {
  https.get(targetUrl);
}

export function fetchStatus(): void {
  https.get("https://api.example.com/status");
}
