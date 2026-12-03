using System.IO;

namespace Equivalence.Sut;

public sealed class CacheStore
{
    public void RemoveCache() => File.Delete("/var/lib/app/cache.bin");

    public void AppendLog(string entry) => File.AppendAllText("/var/log/app.log", entry);
}
