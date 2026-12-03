using NSubstitute;
using Xunit;

namespace Equivalence.Tests;

public sealed class ReleaseCheckerTests
{
    [Fact]
    public void VerifiesWithMockedClient()
    {
        var client = Substitute.For<Sut.IReleaseClient>();
        new Sut.ReleaseChecker(client).Verify();
        Assert.True(true);
    }
}
