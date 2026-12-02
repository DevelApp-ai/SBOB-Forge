import { describe, it } from "vitest";

import { runCommand } from "../sut/runner";

describe("shell runner", () => {
  it("runs command via shell", () => {
    runCommand();
  });
});
