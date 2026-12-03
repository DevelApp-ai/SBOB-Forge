#include <stdio.h>

void save_cache(const char *payload)
{
    FILE *f = fopen("%PackageRoot%/cache/last.json", "w");
    if (f != NULL) fclose(f);
}

void load_settings(void)
{
    FILE *f = fopen("%ConfigDir%/settings.json", "r");
    if (f != NULL) fclose(f);
}

void load_data(const char *dataPath)
{
    FILE *f = fopen(dataPath, "r");
    if (f != NULL) fclose(f);
}
