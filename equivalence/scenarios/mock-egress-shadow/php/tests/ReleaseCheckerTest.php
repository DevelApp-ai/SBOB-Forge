<?php

namespace Equiv\Tests;

use Equiv\ReleaseChecker;
use Equiv\ReleaseClient;
use PHPUnit\Framework\TestCase;

final class ReleaseCheckerTest extends TestCase
{
    public function testVerifiesWithMockedClient(): void
    {
        $client = $this->createMock(ReleaseClient::class);
        $checker = new ReleaseChecker($client);
        $checker->verify();
    }
}
