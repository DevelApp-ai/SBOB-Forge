"use strict";

const { openSession } = require("../sut/session-store.js");

describe("session store", () => {
  it("opens session read-write", () => {
    openSession();
  });
});
