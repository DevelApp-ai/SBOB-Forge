#include <catch2/catch_test_macros.hpp>

TEST_CASE("relays and fetches", "[client]")
{
    equiv::StatusClient client;
    client.relay("https://internal.example.net/job");
    client.fetchStatus();
}
