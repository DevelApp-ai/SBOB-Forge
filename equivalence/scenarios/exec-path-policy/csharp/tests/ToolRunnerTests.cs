using Xunit;

namespace Equivalence.Tests;

public sealed class ToolRunnerTests
{
    [Fact]
    public void RunsStatusAndProbe()
    {
        var runner = new Sut.ToolRunner();
        runner.RunStatus();
        runner.RunProbe();
    }
}
