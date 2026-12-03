<?php

namespace Equiv\Tests;

use Equiv\CacheStore;
use PHPUnit\Framework\TestCase;

final class CacheStoreTest extends TestCase
{
    public function testRemovesCacheAndAppendsLog(): void
    {
        $store = new CacheStore();
        $store->removeCache();
        $store->appendLog("entry");
    }
}
