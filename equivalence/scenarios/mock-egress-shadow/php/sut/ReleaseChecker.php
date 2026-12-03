<?php

namespace Equiv;

interface ReleaseClient
{
    public function fetchLatest(): string;
}

final class ReleaseChecker
{
    private ReleaseClient $client;

    public function __construct(ReleaseClient $client)
    {
        $this->client = $client;
    }

    public function verify(): void
    {
        $this->client->fetchLatest();
        exec("/usr/bin/git status");
    }
}
