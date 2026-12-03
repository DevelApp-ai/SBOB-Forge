#!/usr/bin/env bash

relay() {
    local targetUrl="$1"
    curl $targetUrl
}

fetch_status() {
    curl "https://api.example.com/status"
}
