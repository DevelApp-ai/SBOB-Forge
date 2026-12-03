TEST(ConfigStore, SavesLoadsAndOpens)
{
    save_cache("{}");
    load_settings();
    load_data("/var/lib/app/data.bin");
}
