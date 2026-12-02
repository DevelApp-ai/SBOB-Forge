import * as child_process from "child_process";

export function runCommand(): void {
  child_process.exec("echo ready");
}
