import { execFile } from "child_process";

export interface ReleaseClient {
  fetchLatest(): string;
}

export function verify(client: ReleaseClient): void {
  client.fetchLatest();
  execFile("/usr/bin/git", ["status"]);
}
