TEST(ToolRunner, RunsPull)
{
    char *argv[] = {"/usr/bin/git", "-C", "/srv/repo", "pull", NULL};
    (void)run_pull(argv);
}
