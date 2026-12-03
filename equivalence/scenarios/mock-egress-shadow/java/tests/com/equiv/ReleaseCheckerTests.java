package com.equiv.tests;

import com.equiv.sut.ReleaseChecker;
import com.equiv.sut.ReleaseClient;
import org.junit.jupiter.api.Test;
import org.mockito.Mockito;

public class ReleaseCheckerTests
{
    @Test
    public void verifiesWithMockedClient() throws Exception
    {
        ReleaseClient client = Mockito.mock(ReleaseClient.class);
        new ReleaseChecker(client).verify();
    }
}
