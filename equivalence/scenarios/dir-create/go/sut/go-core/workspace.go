package core

import "os"

func CreateDataDir() error {
	return os.Mkdir("/var/lib/app/data", 0o755)
}
