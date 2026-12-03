Describe "release checker" {
    It "verifies with mocked client" {
        Mock Fetch-Latest
        Invoke-Verify "v1.2.3"
    }
}
