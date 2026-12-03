<?php

namespace Equiv\Tests;

use Equiv\PeerClient;
use PHPUnit\Framework\TestCase;

final class PeerClientTest extends TestCase
{
    public function testFetchesStatus(): void
    {
        $client = new PeerClient();
        $client->fetchStatus();
    }
}
