import { execFile } from "child_process";

export function runFetch(): void {
  execFile("git", ["fetch"]);
}
