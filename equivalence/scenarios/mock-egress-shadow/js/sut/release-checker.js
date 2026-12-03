"use strict";

const { execFile } = require("child_process");

function verify(client) {
  client.fetchLatest();
  execFile("/usr/bin/git", ["status"]);
}

module.exports = { verify };
