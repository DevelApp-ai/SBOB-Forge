import { describe, it } from "vitest";

import { runFetch } from "../sut/store";

describe("tool runner", () => {
  it("runs git fetch", () => {
    runFetch();
  });
});
