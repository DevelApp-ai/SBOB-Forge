#include <boost/asio.hpp>

namespace equiv {

class PeerClient
{
public:
    void syncRemote()
    {
        boost::asio::ip::tcp::resolver resolver;
        resolver.resolve("203.0.113.10", "8080");
    }
};

} // namespace equiv
