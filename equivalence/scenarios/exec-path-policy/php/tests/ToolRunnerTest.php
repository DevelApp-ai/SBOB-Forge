<?php

namespace Equiv\Tests;

use Equiv\ToolRunner;
use PHPUnit\Framework\TestCase;

final class ToolRunnerTest extends TestCase
{
    public function testRunsStatusAndProbe(): void
    {
        $runner = new ToolRunner();
        $runner->runStatus();
        $runner->runProbe();
    }
}
