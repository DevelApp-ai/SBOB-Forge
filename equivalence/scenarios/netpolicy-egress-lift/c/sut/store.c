#include <netdb.h>

int relay(const char *targetUrl)
{
    struct addrinfo hints, *res;
    getaddrinfo(targetUrl, "443", &hints, &res);
    return 0;
}

int fetch_status(void)
{
    struct addrinfo hints, *res;
    getaddrinfo("api.example.com", "443", &hints, &res);
    return 0;
}
