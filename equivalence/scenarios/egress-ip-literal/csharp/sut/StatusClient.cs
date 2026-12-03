namespace Equivalence.Sut;

public sealed class PeerClient
{
    public string FetchStatus()
    {
        using var http = new System.Net.Http.HttpClient();
        return http.GetStringAsync("http://203.0.113.10:8080/status").Result;
    }
}
