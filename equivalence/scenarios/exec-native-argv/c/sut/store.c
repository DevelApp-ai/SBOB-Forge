int run_git_fetch(void)
{
    execvp("git", (char *[]){"/usr/bin/git", "fetch", NULL});
    return 0;
}
