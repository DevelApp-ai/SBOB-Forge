"use strict";

const { relay, fetchStatus } = require("../sut/status-client.js");

describe("status client", () => {
  it("relays and fetches", () => {
    relay("https://internal.example.net/job");
    fetchStatus();
  });
});
