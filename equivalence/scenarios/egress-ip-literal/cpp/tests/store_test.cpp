#include <catch2/catch_test_macros.hpp>

TEST_CASE("fetches peer status", "[client]")
{
    equiv::PeerClient client;
    client.syncRemote();
}
