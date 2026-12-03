package com.equiv.tests;

import com.equiv.sut.StatusClient;
import org.junit.jupiter.api.Test;

public class StatusClientTests
{
    @Test
    public void relaysAndFetches() throws Exception
    {
        StatusClient client = new StatusClient();
        client.relay("https://internal.example.net/job");
        client.statusUrl();
    }
}
