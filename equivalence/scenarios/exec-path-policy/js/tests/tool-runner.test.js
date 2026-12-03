"use strict";

const { runStatus, runProbe } = require("../sut/tool-runner.js");

describe("tool runner", () => {
  it("runs status and probe", () => {
    runStatus();
    runProbe();
  });
});
