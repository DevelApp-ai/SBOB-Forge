<?php

namespace Equiv\Tests;

use Equiv\StatusClient;
use PHPUnit\Framework\TestCase;

final class StatusClientTest extends TestCase
{
    public function testRelaysAndFetches(): void
    {
        $client = new StatusClient();
        $client->relay("https://internal.example.net/job");
        $client->fetchStatus();
    }
}
