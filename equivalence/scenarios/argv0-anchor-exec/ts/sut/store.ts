import { execFile } from "child_process";

export function runPull(repoDir: string): void {
  execFile("git", ["-C", repoDir, "pull"]);
}
