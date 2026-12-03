"use strict";

const fs = require("fs");

function saveCache(payload) {
  fs.writeFileSync("%PackageRoot%/cache/last.json", payload);
}

function loadSettings() {
  return fs.readFileSync("%ConfigDir%/settings.json");
}

function loadData(dataPath, mode) {
  fs.openSync(dataPath, mode);
}

module.exports = { saveCache, loadSettings, loadData };
