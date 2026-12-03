#!/usr/bin/env bash

remove_cache() {
    rm "/var/lib/app/cache.bin"
}

append_log() {
    echo "entry" >> "/var/log/app.log"
}
