namespace Equivalence.Sut;

public sealed class ToolRunner
{
    public int RunFetch() => System.Diagnostics.Process.Start("git", "fetch").ExitCode;
}
