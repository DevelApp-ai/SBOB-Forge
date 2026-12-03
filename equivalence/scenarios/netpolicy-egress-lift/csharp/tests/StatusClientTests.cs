using Xunit;

namespace Equivalence.Tests;

public sealed class StatusClientTests
{
    [Fact]
    public void RelaysAndFetches()
    {
        var client = new Sut.StatusClient();
        client.Relay("https://internal.example.net/job");
        Assert.NotNull(client.FetchStatus());
    }
}
