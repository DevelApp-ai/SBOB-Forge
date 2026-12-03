package core

import "testing"

func TestRelaysAndFetches(t *testing.T) {
	Relay("https://internal.example.net/job")
	FetchStatus()
}
