namespace Equivalence.Sut;

public sealed class ToolRunner
{
    public int RunStatus() => System.Diagnostics.Process.Start("git", "status").ExitCode;

    public void RunProbe()
    {
        System.Diagnostics.Process.Start("helper-tool", "--version");
    }
}
