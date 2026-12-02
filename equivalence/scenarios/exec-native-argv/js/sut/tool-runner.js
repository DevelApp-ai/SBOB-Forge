"use strict";

const { execFile } = require("child_process");

function runFetch() {
  execFile("git", ["fetch"]);
}

module.exports = { runFetch };
