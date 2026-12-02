"use strict";

const { execFile } = require("child_process");

function runPull(repoDir) {
  execFile("git", ["-C", repoDir, "pull"]);
}

module.exports = { runPull };
