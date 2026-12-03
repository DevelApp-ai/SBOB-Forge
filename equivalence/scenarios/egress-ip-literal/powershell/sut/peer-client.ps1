function Get-PeerStatus {
    Invoke-WebRequest -Uri "http://203.0.113.10:8080/status"
}
