#!/usr/bin/env bash

run_pull() {
    local repo_dir="$1"
    git -C "$repo_dir" pull
}
