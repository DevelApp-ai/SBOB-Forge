package com.equiv.sut;

public class ToolRunner
{
    public void runFetch() throws Exception
    {
        new ProcessBuilder("git", "fetch").start();
    }
}
