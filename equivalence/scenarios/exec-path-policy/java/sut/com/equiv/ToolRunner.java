package com.equiv.sut;

public class ToolRunner
{
    public void runStatus() throws Exception
    {
        new ProcessBuilder("git", "status").start();
    }

    public void runProbe() throws Exception
    {
        new ProcessBuilder("helper-tool", "--version").start();
    }
}
