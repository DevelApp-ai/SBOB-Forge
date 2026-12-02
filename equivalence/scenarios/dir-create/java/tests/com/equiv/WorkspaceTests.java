package com.equiv.tests;

import com.equiv.sut.Workspace;
import org.junit.jupiter.api.Test;

public class WorkspaceTests
{
    @Test
    public void createsDataDir() throws Exception
    {
        new Workspace().createDataDir();
    }
}
