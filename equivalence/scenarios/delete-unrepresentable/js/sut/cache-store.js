"use strict";

const fs = require("fs");

function removeCache() {
  fs.unlinkSync("/var/lib/app/cache.bin");
}

function appendLog(entry) {
  fs.appendFileSync("/var/log/app.log", entry);
}

module.exports = { removeCache, appendLog };
