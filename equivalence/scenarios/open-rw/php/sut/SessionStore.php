<?php

namespace Equiv;

class SessionStore
{
    public function openSession(): void
    {
        $handle = fopen("/var/lib/app/session.db", "r+");
        fclose($handle);
    }
}
