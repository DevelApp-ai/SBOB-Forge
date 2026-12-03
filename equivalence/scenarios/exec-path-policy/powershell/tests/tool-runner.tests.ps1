Describe "tool runner" {
    It "runs status and probe" {
        Invoke-GitStatus
        Invoke-HelperProbe
    }
}
