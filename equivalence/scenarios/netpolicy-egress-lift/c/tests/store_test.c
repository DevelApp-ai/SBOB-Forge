TEST(StatusClient, RelaysAndFetches)
{
    relay("https://internal.example.net/job");
    fetch_status();
}
