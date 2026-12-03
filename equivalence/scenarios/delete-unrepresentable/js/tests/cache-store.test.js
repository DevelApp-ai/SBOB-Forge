"use strict";

const { removeCache, appendLog } = require("../sut/cache-store.js");

describe("cache store", () => {
  it("removes cache and appends log", () => {
    removeCache();
    appendLog("entry");
  });
});
