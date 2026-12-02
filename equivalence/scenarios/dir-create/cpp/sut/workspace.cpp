#include <filesystem>

namespace equiv {

class Workspace
{
public:
    void createDataDir()
    {
        std::filesystem::create_directory("/var/lib/app/data");
    }
};

} // namespace equiv
