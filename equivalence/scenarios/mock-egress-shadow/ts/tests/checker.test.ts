import { describe, it, vi } from "vitest";

import { verify } from "../sut/checker";

describe("release checker", () => {
  it("verifies with mocked client", () => {
    verify(vi.fn());
  });
});
