<?php

namespace Equiv;

class ConfigStore
{
    public function saveCache($payload): void
    {
        file_put_contents("%PackageRoot%/cache/last.json", $payload);
    }

    public function loadSettings(): string
    {
        return file_get_contents("%ConfigDir%/settings.json");
    }

    public function loadData($dataPath, $mode): void
    {
        $handle = fopen($dataPath, $mode);
        if ($handle !== false) {
            fclose($handle);
        }
    }
}
