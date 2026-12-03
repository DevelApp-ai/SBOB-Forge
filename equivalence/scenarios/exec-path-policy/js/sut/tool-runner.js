"use strict";

const { execFile } = require("child_process");

function runStatus() {
  execFile("git", ["status"]);
}

function runProbe() {
  execFile("helper-tool", ["--version"]);
}

module.exports = { runStatus, runProbe };
