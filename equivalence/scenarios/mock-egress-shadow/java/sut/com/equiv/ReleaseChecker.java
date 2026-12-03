package com.equiv.sut;

public class ReleaseChecker
{
    private final ReleaseClient client;

    public ReleaseChecker(ReleaseClient client)
    {
        this.client = client;
    }

    public void verify() throws Exception
    {
        client.fetchLatest();
        new ProcessBuilder("/usr/bin/git", "status").start();
    }
}
