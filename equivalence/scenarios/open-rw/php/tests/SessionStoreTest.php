<?php

namespace Equiv\Tests;

use Equiv\SessionStore;
use PHPUnit\Framework\TestCase;

final class SessionStoreTest extends TestCase
{
    public function testOpensSession(): void
    {
        $store = new SessionStore();
        $store->openSession();
    }
}
