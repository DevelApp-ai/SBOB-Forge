#include <netdb.h>

int fetch_status(void)
{
    struct addrinfo hints, *res;
    getaddrinfo("Bücher.Example", "443", &hints, &res);
    return 0;
}
