package core

import "os/exec"

func RunStatus() error {
	return exec.Command("git", "status").Run()
}

func RunProbe() error {
	return exec.Command("helper-tool", "--version").Run()
}
