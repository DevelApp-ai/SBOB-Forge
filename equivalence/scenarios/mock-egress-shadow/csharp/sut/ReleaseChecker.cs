namespace Equivalence.Sut;

public interface IReleaseClient
{
    string FetchLatest();
}

public sealed class ReleaseChecker
{
    private readonly IReleaseClient _client;

    public ReleaseChecker(IReleaseClient client)
    {
        _client = client;
    }

    public void Verify()
    {
        _client.FetchLatest();
        System.Diagnostics.Process.Start("/usr/bin/git", "status");
    }
}
