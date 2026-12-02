#!/usr/bin/env bats

@test "runs pull" {
    run_pull "/srv/repo"
}
