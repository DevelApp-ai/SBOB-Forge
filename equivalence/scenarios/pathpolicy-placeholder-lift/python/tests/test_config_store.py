from equiv_core import config_store


def test_saves_loads_and_opens():
    config_store.save_cache("{}")
    config_store.load_settings()
    config_store.load_data("/var/lib/app/data.bin", "r")
