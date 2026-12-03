package com.equiv.sut;

import java.net.Socket;

public class PeerClient
{
    public Socket statusPeer() throws Exception
    {
        return new Socket("203.0.113.10", 8080);
    }
}
