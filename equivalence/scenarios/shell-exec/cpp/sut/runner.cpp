#include <cstdlib>

namespace equiv {

class ShellRunner
{
public:
    int runCommand()
    {
        return std::system("echo ready");
    }
};

} // namespace equiv
