<?php

namespace Equiv;

class PeerClient
{
    public function fetchStatus(): string
    {
        $curl = curl_init("http://203.0.113.10:8080/status");
        curl_setopt($curl, CURLOPT_RETURNTRANSFER, true);
        $body = curl_exec($curl);
        curl_close($curl);
        return $body;
    }
}
