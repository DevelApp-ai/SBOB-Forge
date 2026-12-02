#include <catch2/catch_test_macros.hpp>

TEST_CASE("creates data dir", "[workspace]")
{
    equiv::Workspace workspace;
    workspace.createDataDir();
}
