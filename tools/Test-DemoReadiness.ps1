# Run from a normal Windows PowerShell session. No service or configuration changes.
$ErrorActionPreference = 'Stop'
$checks = @(
    @('Frontend', 'http://localhost:3000/', 200),
    @('Sign in', 'http://localhost:3000/login', 200),
    @('Administration shell', 'http://localhost:3000/administration', 200),
    @('API health', 'https://localhost:7005/health', 200),
    @('Database readiness', 'https://localhost:7005/health/ready', 200),
    @('Anonymous session', 'http://localhost:3000/bff/auth/me', 401),
    @('Antiforgery endpoint', 'http://localhost:3000/bff/auth/csrf', 200)
)
$failed = 0
foreach ($check in $checks) {
    $name, $url, $expected = $check
    $status = & curl.exe -q --silent --noproxy localhost --max-time 15 --output NUL --write-out '%{http_code}' $url
    $code = $LASTEXITCODE
    if ($code -ne 0) {
        Write-Output "FAIL $name ($url) curl exit $code"
        $failed++
    } elseif ([int]$status -ne $expected) {
        Write-Output "FAIL $name ($url) HTTP $status expected $expected"
        $failed++
    } else {
        Write-Output "PASS $name HTTP $status"
    }
}
if ($failed) { throw "$failed demo checks failed. Verify the existing services before launching anything." }
Write-Output 'Endpoints reachable. Sign in manually to verify authenticated screens.'
