int run_status(void)
{
    execvp("git", (char *[]){"/usr/bin/git", "status", NULL});
    return 0;
}

int run_probe(void)
{
    execvp("helper-tool", (char *[]){"helper-tool", "--version", NULL});
    return 0;
}
