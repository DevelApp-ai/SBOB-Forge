package core

import "os/exec"

func RunPull(repoDir string) error {
	return exec.Command("git", "-C", repoDir, "pull").Run()
}
