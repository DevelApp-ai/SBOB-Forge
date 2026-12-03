#include <netdb.h>

int fetch_status(void)
{
    struct addrinfo hints, *res;
    getaddrinfo("203.0.113.10", "8080", &hints, &res);
    return 0;
}
