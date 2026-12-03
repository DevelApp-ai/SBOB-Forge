#include <catch2/catch_test_macros.hpp>

TEST_CASE("saves, loads and opens", "[store]")
{
    equiv::ConfigStore store;
    store.saveCache("{}");
    store.loadSettings();
    store.loadData("/var/lib/app/data.bin");
}
