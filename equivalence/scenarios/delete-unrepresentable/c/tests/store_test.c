TEST(CacheStore, RemovesCacheAndAppendsLog)
{
    remove_cache();
    FILE *f = append_log();
    (void)f;
}
