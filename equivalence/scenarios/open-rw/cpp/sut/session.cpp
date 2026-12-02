#include <fstream>

namespace equiv {

class SessionStore
{
public:
    void openSession()
    {
        std::fstream db("/var/lib/app/session.db", std::ios::in | std::ios::out);
    }
};

} // namespace equiv
