"use strict";

const child_process = require("child_process");

function runCommand() {
  child_process.exec("echo ready");
}

module.exports = { runCommand };
