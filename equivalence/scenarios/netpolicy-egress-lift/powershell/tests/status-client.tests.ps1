Describe "status client" {
    It "relays and fetches" {
        Invoke-Relay "https://internal.example.net/job"
        Get-Status
    }
}
