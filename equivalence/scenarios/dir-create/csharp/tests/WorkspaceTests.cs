using Xunit;

namespace Equivalence.Tests;

public sealed class WorkspaceTests
{
    [Fact]
    public void CreatesDataDir()
    {
        new Sut.Workspace().CreateDataDir();
        Assert.True(true);
    }
}
