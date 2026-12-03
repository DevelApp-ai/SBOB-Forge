"use strict";

const { verify } = require("../sut/release-checker.js");

describe("release checker", () => {
  it("verifies with mocked client", () => {
    verify(jest.fn());
  });
});
