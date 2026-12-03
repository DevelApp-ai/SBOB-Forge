#!/usr/bin/env bats

@test "removes cache and appends log" {
    remove_cache
    append_log
}
