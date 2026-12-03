#include <boost/asio.hpp>

namespace equiv {

class StatusClient
{
public:
    void relay(const std::string& targetUrl)
    {
        boost::asio::ip::tcp::resolver resolver;
        resolver.resolve(targetUrl, "443");
    }

    void fetchStatus()
    {
        boost::asio::ip::tcp::resolver resolver;
        resolver.resolve("api.example.com", "443");
    }
};

} // namespace equiv
