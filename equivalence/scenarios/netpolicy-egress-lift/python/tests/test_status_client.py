from equiv_core import status_client


def test_relays_and_fetches():
    status_client.relay("https://internal.example.net/job")
    status_client.fetch_status()
