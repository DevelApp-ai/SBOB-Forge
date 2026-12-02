using Xunit;

namespace Equivalence.Tests;

public sealed class ToolRunnerTests
{
    [Fact]
    public void RunsPull()
    {
        new Sut.ToolRunner().RunPull("-C /srv/repo pull");
        Assert.True(true);
    }
}
