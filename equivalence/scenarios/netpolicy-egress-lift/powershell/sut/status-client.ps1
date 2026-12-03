function Invoke-Relay {
    param($targetUrl)
    Invoke-WebRequest -Uri $targetUrl
}

function Get-Status {
    Invoke-WebRequest -Uri "https://api.example.com/status"
}
