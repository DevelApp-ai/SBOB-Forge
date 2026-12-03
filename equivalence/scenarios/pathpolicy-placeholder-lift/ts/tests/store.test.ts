import { describe, it } from "vitest";

import { saveCache, loadSettings, loadData } from "../sut/store";

describe("config store", () => {
  it("saves, loads and opens", () => {
    saveCache("{}");
    loadSettings();
    loadData("/var/lib/app/data.bin", "r");
  });
});
