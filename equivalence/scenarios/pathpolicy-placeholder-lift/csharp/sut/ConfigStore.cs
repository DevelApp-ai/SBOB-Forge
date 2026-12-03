using System.IO;

namespace Equivalence.Sut;

public sealed class ConfigStore
{
    public void SaveCache(string payload)
    {
        File.WriteAllText("%PackageRoot%/cache/last.json", payload);
    }

    public string LoadSettings()
    {
        return File.ReadAllText("%ConfigDir%/settings.json");
    }

    public void LoadData(string dataPath)
    {
        using var stream = File.Open(dataPath, FileMode.Open);
    }
}
