#include <stdio.h>
#include <unistd.h>

void remove_cache(void)
{
    unlink("/var/lib/app/cache.bin");
}

FILE *append_log(void)
{
    return fopen("/var/log/app.log", "a");
}
