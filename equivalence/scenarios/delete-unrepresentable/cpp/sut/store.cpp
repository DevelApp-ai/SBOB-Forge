#include <filesystem>
#include <fstream>

namespace equiv {

class CacheStore
{
public:
    void removeCache()
    {
        std::filesystem::remove("/var/lib/app/cache.bin");
    }

    void appendLog()
    {
        std::ofstream log("/var/log/app.log", std::ios::app);
        log << "entry";
    }
};

} // namespace equiv
