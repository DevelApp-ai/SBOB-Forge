#include <fcntl.h>

int open_session(void)
{
    return open("/var/lib/app/session.db", O_RDWR);
}
