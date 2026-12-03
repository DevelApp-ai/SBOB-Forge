"use strict";

const { fetchPeerStatus } = require("../sut/peer-client.js");

describe("peer client", () => {
  it("fetches peer status", () => {
    fetchPeerStatus();
  });
});
