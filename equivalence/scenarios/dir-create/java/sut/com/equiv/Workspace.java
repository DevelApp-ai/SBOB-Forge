package com.equiv.sut;

import java.nio.file.Files;
import java.nio.file.Path;

public class Workspace
{
    public void createDataDir() throws Exception
    {
        Files.createDirectories(Path.of("/var/lib/app/data"));
    }
}
