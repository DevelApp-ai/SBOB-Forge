function Invoke-ToolPull {
    param([string]$RepoDir)
    & "git" "-C" $RepoDir "pull"
}
