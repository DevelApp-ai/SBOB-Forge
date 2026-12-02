#include <sys/stat.h>

int create_data_dir(void)
{
    return mkdir("/var/lib/app/data", 0755);
}
