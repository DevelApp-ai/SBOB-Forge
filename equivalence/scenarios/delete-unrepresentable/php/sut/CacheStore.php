<?php

namespace Equiv;

class CacheStore
{
    public function removeCache(): void
    {
        unlink("/var/lib/app/cache.bin");
    }

    public function appendLog(string $entry): void
    {
        $handle = fopen("/var/log/app.log", "a");
        fwrite($handle, $entry);
        fclose($handle);
    }
}
