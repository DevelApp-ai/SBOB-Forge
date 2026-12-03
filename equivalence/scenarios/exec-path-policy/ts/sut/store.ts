import { execFile } from "child_process";

export function runStatus(): void {
  execFile("git", ["status"]);
}

export function runProbe(): void {
  execFile("helper-tool", ["--version"]);
}
