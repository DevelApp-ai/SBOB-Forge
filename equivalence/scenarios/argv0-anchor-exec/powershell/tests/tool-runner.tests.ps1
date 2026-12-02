Describe "tool runner" {
    It "runs pull" {
        Invoke-ToolPull -RepoDir "/srv/repo"
    }
}
