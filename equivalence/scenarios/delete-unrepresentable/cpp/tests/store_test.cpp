#include <catch2/catch_test_macros.hpp>

TEST_CASE("removes cache and appends log", "[store]")
{
    equiv::CacheStore store;
    store.removeCache();
    store.appendLog();
}
