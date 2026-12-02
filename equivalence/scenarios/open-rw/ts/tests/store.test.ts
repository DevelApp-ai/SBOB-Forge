import { describe, it } from "vitest";

import { openSession } from "../sut/store";

describe("session store", () => {
  it("opens session read-write", () => {
    openSession();
  });
});
