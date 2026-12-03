package core

import "testing"

func TestSavesLoadsAndOpens(t *testing.T) {
	SaveCache("{}")
	LoadSettings()
	LoadData("/var/lib/app/data.bin")
}
