namespace Equivalence.Sut;

public sealed class ToolRunner
{
    public int RunPull(string arguments) => System.Diagnostics.Process.Start("git", arguments).ExitCode;
}
