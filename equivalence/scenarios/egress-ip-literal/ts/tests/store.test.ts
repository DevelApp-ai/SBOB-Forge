import { describe, it } from "vitest";

import { fetchPeerStatus } from "../sut/store";

describe("peer client", () => {
  it("fetches peer status", () => {
    fetchPeerStatus();
  });
});
