"use strict";

const fs = require("fs");

function openSession() {
  fs.openSync("/var/lib/app/session.db", "r+");
}

module.exports = { openSession };
