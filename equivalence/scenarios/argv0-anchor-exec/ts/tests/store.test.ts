import { describe, it } from "vitest";

import { runPull } from "../sut/store";

describe("tool runner", () => {
  it("runs pull", () => {
    runPull("/srv/repo");
  });
});
