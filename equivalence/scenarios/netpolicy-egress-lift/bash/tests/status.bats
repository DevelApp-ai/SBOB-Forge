#!/usr/bin/env bats

@test "relays and fetches" {
    relay "https://internal.example.net/job"
    fetch_status
}
