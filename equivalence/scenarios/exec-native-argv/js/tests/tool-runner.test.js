"use strict";

const { runFetch } = require("../sut/tool-runner.js");

describe("tool runner", () => {
  it("runs git fetch", () => {
    runFetch();
  });
});
