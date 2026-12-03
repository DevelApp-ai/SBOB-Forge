package core

import "testing"

func TestRemovesCacheAndAppendsLog(t *testing.T) {
	RemoveCache()
	AppendLog("entry")
}
