import * as fs from "fs";

export function removeCache(): void {
  fs.unlinkSync("/var/lib/app/cache.bin");
}

export function appendLog(entry: string): void {
  fs.appendFileSync("/var/log/app.log", entry);
}
