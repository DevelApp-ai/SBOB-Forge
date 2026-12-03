from equiv_core import cache_store


def test_removes_cache_and_appends_log():
    cache_store.remove_cache()
    cache_store.append_log("entry")
