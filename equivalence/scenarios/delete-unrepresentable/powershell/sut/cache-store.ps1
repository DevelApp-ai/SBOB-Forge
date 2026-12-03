function Remove-Cache {
    Remove-Item -Path "/var/lib/app/cache.bin"
}

function Add-LogEntry {
    param($Entry)
    Add-Content -Path "/var/log/app.log" -Value $Entry
}
