import * as fs from "fs";

export function saveCache(payload: string): void {
  fs.writeFileSync("%PackageRoot%/cache/last.json", payload);
}

export function loadSettings(): string {
  return fs.readFileSync("%ConfigDir%/settings.json", "utf8");
}

export function loadData(dataPath: string, mode: string): void {
  fs.openSync(dataPath, mode);
}
