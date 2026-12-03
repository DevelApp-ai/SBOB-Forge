Describe "cache store" {
    It "removes cache and appends log" {
        Remove-Cache
        Add-LogEntry "entry"
    }
}
