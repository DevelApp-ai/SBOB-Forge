import { describe, it } from "vitest";

import { runStatus, runProbe } from "../sut/store";

describe("tool runner", () => {
  it("runs status and probe", () => {
    runStatus();
    runProbe();
  });
});
