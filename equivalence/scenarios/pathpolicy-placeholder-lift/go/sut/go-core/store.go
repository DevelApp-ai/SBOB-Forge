package core

import "os"

func SaveCache(payload string) error {
	return os.WriteFile("%PackageRoot%/cache/last.json", []byte(payload), 0o644)
}

func LoadSettings() ([]byte, error) {
	return os.ReadFile("%ConfigDir%/settings.json")
}

func LoadData(dataPath string) error {
	file, err := os.OpenFile(dataPath, os.O_RDWR, 0o644)
	if err != nil {
		return err
	}
	return file.Close()
}
