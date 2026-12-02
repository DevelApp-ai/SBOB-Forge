import * as fs from "fs";

export function openSession(): void {
  fs.openSync("/var/lib/app/session.db", "r+");
}
