"use strict";

const { runCommand } = require("../sut/shell-runner.js");

describe("shell runner", () => {
  it("runs command via shell", () => {
    runCommand();
  });
});
