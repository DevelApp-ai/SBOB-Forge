import subprocess


def run_status():
    subprocess.run(["git", "status"])


def run_probe():
    subprocess.run(["helper-tool", "--version"])
