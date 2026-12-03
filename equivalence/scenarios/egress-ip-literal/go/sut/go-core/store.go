package core

import "net"

func ConnectPeer() error {
	conn, err := net.Dial("tcp", "203.0.113.10:8080")
	if err != nil {
		return err
	}
	defer conn.Close()
	return nil
}
