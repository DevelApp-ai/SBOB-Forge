package core

import "os"

func OpenSession() error {
	f, err := os.OpenFile("/var/lib/app/session.db", os.O_RDWR, 0o644)
	if err != nil {
		return err
	}
	return f.Close()
}
