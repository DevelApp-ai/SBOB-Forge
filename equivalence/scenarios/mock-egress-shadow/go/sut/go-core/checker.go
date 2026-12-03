package core

import "os/exec"

type ReleaseClient interface {
	FetchLatest() string
}

func Verify(client ReleaseClient) error {
	client.FetchLatest()
	return exec.Command("/usr/bin/git", "status").Run()
}
