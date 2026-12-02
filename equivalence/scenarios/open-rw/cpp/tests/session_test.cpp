#include <catch2/catch_test_macros.hpp>

TEST_CASE("opens session read-write", "[session]")
{
    equiv::SessionStore store;
    store.openSession();
}
