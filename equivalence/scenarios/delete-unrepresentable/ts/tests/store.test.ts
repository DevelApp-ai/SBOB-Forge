import { describe, it } from "vitest";

import { appendLog, removeCache } from "../sut/store";

describe("cache store", () => {
  it("removes cache and appends log", () => {
    removeCache();
    appendLog("entry");
  });
});
