<?php

namespace Equiv;

class ToolRunner
{
    public function runStatus(): void
    {
        exec("git status");
    }

    public function runProbe(): void
    {
        exec("helper-tool --version");
    }
}
