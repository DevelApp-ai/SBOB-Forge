package core

import "net/http"

func Relay(targetUrl string) error {
	resp, err := http.Get(targetUrl)
	if err != nil {
		return err
	}
	defer resp.Body.Close()
	return nil
}

func FetchStatus() error {
	resp, err := http.Get("https://api.example.com/status")
	if err != nil {
		return err
	}
	defer resp.Body.Close()
	return nil
}
