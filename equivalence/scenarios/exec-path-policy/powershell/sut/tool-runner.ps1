function Invoke-GitStatus {
    & "git" "status"
}

function Invoke-HelperProbe {
    & "helper-tool" "--version"
}
