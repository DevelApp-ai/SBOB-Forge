package com.equiv.tests;

import com.equiv.sut.PeerClient;
import org.junit.jupiter.api.Test;

public class PeerClientTests
{
    @Test
    public void connectsStatusPeer() throws Exception
    {
        new PeerClient().statusPeer();
    }
}
