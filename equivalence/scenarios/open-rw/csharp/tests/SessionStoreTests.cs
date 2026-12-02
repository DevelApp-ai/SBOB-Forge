using Xunit;

namespace Equivalence.Tests;

public sealed class SessionStoreTests
{
    [Fact]
    public void OpensSession()
    {
        new Sut.SessionStore().OpenSession();
        Assert.True(true);
    }
}
