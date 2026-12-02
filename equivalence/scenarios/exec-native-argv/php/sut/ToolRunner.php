<?php

namespace Equiv;

class ToolRunner
{
    public function runFetch(): void
    {
        exec("git fetch");
    }
}
