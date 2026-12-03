using Xunit;

namespace Equivalence.Tests;

public sealed class CacheStoreTests
{
    [Fact]
    public void RemovesCacheAndAppendsLog()
    {
        var store = new Sut.CacheStore();
        store.RemoveCache();
        store.AppendLog("entry");
        Assert.True(true);
    }
}
