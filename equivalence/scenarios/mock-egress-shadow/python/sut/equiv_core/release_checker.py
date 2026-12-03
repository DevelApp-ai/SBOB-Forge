import subprocess


def verify(client):
    client.fetch_latest()
    subprocess.run(["/usr/bin/git", "status"])
