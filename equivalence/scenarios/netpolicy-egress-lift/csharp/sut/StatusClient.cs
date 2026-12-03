namespace Equivalence.Sut;

public sealed class StatusClient
{
    public string Relay(string targetUrl)
    {
        using var http = new System.Net.Http.HttpClient();
        return http.GetStringAsync(targetUrl).Result;
    }

    public string FetchStatus()
    {
        using var http = new System.Net.Http.HttpClient();
        return http.GetStringAsync("https://api.example.com/status").Result;
    }
}
