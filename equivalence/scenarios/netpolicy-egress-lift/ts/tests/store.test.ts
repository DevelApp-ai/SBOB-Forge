import { describe, it } from "vitest";

import { relay, fetchStatus } from "../sut/store";

describe("status client", () => {
  it("relays and fetches", () => {
    relay("https://internal.example.net/job");
    fetchStatus();
  });
});
