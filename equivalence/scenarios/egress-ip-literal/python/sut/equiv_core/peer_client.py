import socket


def connect_peer():
    return socket.create_connection(("203.0.113.10", 8080))
