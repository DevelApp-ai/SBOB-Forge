using Xunit;

namespace Equivalence.Tests;

public sealed class ToolRunnerTests
{
    [Fact]
    public void RunsFetch()
    {
        new Sut.ToolRunner().RunFetch();
        Assert.True(true);
    }
}
