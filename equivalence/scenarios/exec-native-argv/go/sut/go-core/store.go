package core

import "os/exec"

func RunFetch() error {
	return exec.Command("git", "fetch").Run()
}
