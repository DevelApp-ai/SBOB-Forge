<?php

namespace Equiv;

class Workspace
{
    public function createDataDir(): void
    {
        mkdir("/var/lib/app/data");
    }
}
