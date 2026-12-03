#include <fstream>

namespace equiv {

class ConfigStore
{
public:
    void saveCache(const std::string& payload)
    {
        std::ofstream out("%PackageRoot%/cache/last.json", std::ios::out | std::ios::trunc);
    }

    void loadSettings()
    {
        std::ifstream in("%ConfigDir%/settings.json");
    }

    void loadData(const std::string& dataPath)
    {
        std::fstream stream(dataPath, std::ios::in);
    }
};

} // namespace equiv
