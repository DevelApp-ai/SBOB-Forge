function Invoke-Verify {
    param($Latest)
    & "/usr/bin/git" "status"
}
