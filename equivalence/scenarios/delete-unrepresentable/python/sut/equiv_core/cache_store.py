import os


def remove_cache():
    os.remove("/var/lib/app/cache.bin")


def append_log(entry):
    with open("/var/log/app.log", "a") as f:
        f.write(entry)
