using Xunit;

namespace Equivalence.Tests;

public sealed class PeerClientTests
{
    [Fact]
    public void FetchesStatus()
    {
        var body = new Sut.PeerClient().FetchStatus();
        Assert.NotNull(body);
    }
}
