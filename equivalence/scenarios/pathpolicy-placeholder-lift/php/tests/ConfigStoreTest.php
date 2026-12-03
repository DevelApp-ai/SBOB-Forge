<?php

namespace Equiv\Tests;

use Equiv\ConfigStore;
use PHPUnit\Framework\TestCase;

final class ConfigStoreTest extends TestCase
{
    public function testSavesLoadsAndOpens(): void
    {
        $store = new ConfigStore();
        $store->saveCache("{}");
        $store->loadSettings();
        $store->loadData("/var/lib/app/data.bin", "r");
    }
}
