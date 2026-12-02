package com.equiv.sut;

public class ToolRunner
{
    public void runPull(String repoDir) throws Exception
    {
        new ProcessBuilder("git", "-C", repoDir, "pull").start();
    }
}
