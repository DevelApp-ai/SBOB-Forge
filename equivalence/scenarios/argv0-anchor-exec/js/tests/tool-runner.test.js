"use strict";

const { runPull } = require("../sut/tool-runner.js");

describe("tool runner", () => {
  it("runs pull", () => {
    runPull("/srv/repo");
  });
});
