int run_pull(char **argv)
{
    execvp("git", argv);
    return 0;
}
