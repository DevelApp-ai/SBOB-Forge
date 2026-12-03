package com.equiv.tests;

import com.equiv.sut.ToolRunner;
import org.junit.jupiter.api.Test;

public class ToolRunnerTests
{
    @Test
    public void runsStatusAndProbe() throws Exception
    {
        ToolRunner runner = new ToolRunner();
        runner.runStatus();
        runner.runProbe();
    }
}
