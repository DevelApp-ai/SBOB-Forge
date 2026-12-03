"use strict";

const { saveCache, loadSettings, loadData } = require("../sut/config-store.js");

describe("config store", () => {
  it("saves, loads and opens", () => {
    saveCache("{}");
    loadSettings();
    loadData("/var/lib/app/data.bin", "r");
  });
});
