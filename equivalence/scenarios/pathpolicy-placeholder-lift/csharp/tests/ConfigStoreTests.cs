using Xunit;

namespace Equivalence.Tests;

public sealed class ConfigStoreTests
{
    [Fact]
    public void SavesLoadsAndOpens()
    {
        var store = new Sut.ConfigStore();
        store.SaveCache("{}");
        store.LoadSettings();
        store.LoadData("/var/lib/app/data.bin");
    }
}
