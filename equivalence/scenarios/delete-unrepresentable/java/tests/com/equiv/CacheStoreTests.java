package com.equiv.tests;

import com.equiv.sut.CacheStore;
import org.junit.jupiter.api.Test;

public class CacheStoreTests
{
    @Test
    public void removesCacheAndAppendsLog() throws Exception
    {
        new CacheStore().removeCache();
        new CacheStore().appendLog("entry");
    }
}
