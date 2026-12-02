using System.IO;

namespace Equivalence.Sut;

public sealed class Workspace
{
    public void CreateDataDir() => Directory.CreateDirectory("/var/lib/app/data");
}
