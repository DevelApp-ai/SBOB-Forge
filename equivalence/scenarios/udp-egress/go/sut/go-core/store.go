package core

import "net"

func SendStatus() error {
	conn, err := net.Dial("udp", "syslog.example.com:514")
	if err != nil {
		return err
	}
	defer conn.Close()
	return nil
}
