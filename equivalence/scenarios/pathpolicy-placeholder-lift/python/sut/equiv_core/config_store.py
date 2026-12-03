def save_cache(payload):
    with open("%PackageRoot%/cache/last.json", "w") as f:
        f.write(payload)


def load_settings():
    with open("%ConfigDir%/settings.json") as f:
        return f.read()


def load_data(dataPath, mode):
    with open(dataPath, mode) as f:
        return f.read()
