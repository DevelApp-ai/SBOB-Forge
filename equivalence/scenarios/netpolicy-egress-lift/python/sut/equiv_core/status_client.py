import requests


def relay(targetUrl):
    return requests.get(targetUrl)


def fetch_status():
    return requests.get("https://api.example.com/status")
