#include <catch2/catch_test_macros.hpp>

TEST_CASE("runs command via shell", "[runner]")
{
    equiv::ShellRunner runner;
    runner.runCommand();
}
