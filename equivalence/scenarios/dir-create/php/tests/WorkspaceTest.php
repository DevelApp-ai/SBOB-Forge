<?php

namespace Equiv\Tests;

use Equiv\Workspace;
use PHPUnit\Framework\TestCase;

final class WorkspaceTest extends TestCase
{
    public function testCreatesDataDir(): void
    {
        $workspace = new Workspace();
        $workspace->createDataDir();
    }
}
