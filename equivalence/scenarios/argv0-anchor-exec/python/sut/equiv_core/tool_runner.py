import subprocess


def run_pull(repo_dir):
    subprocess.run(["git", "-C", repo_dir, "pull"])
