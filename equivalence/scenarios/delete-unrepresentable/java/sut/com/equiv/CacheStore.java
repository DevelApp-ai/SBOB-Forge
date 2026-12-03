package com.equiv.sut;

import java.io.FileWriter;
import java.nio.file.Files;
import java.nio.file.Path;

public class CacheStore
{
    public void removeCache() throws Exception
    {
        Files.delete(Path.of("/var/lib/app/cache.bin"));
    }

    public void appendLog(String entry) throws Exception
    {
        FileWriter writer = new FileWriter("/var/log/app.log", true);
        writer.append(entry);
        writer.close();
    }
}
