package core

import "testing"

func TestRunsPull(t *testing.T) {
	_ = RunPull("/srv/repo")
}
