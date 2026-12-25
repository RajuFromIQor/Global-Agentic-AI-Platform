param(
    [string]$DatabaseName = 'vgpt_q04_test_1a377f93'
)

$ErrorActionPreference = 'Stop'
if ($DatabaseName -notmatch '^vgpt_q04_test_[A-Za-z0-9_]+$' -or $DatabaseName -eq 'vgpt_dev') {
    throw 'Only a dedicated vgpt_q04_test_* database is allowed.'
}

$project = Join-Path $PSScriptRoot '..\..\src\Vgpt.Api\Vgpt.Api.csproj'
$userSecretsId = [regex]::Match((Get-Content -LiteralPath $project -Raw), '<UserSecretsId>([^<]+)</UserSecretsId>').Groups[1].Value
if ([string]::IsNullOrWhiteSpace($userSecretsId)) { throw 'The API UserSecretsId is missing.' }
$secretPath = Join-Path $env:APPDATA "Microsoft\UserSecrets\$userSecretsId\secrets.json"
if (-not (Test-Path -LiteralPath $secretPath)) { throw 'The API User Secrets store is unavailable in this Windows session.' }
$secrets = Get-Content -LiteralPath $secretPath -Raw | ConvertFrom-Json
if ([string]::IsNullOrWhiteSpace($secrets.VGPT_DB_USER) -or [string]::IsNullOrWhiteSpace($secrets.VGPT_DB_PASSWORD)) {
    throw 'VGPT_DB_USER and VGPT_DB_PASSWORD are required in the API User Secrets store.'
}

$names = @('VGPT_DB_USER', 'VGPT_DB_PASSWORD', 'VGPT_DB_NAME', 'VGPT_RBAC_TEST_DATABASE')
$previous = @{}
foreach ($name in $names) { $previous[$name] = [Environment]::GetEnvironmentVariable($name, 'Process') }
try {
    [Environment]::SetEnvironmentVariable('VGPT_DB_USER', $secrets.VGPT_DB_USER, 'Process')
    [Environment]::SetEnvironmentVariable('VGPT_DB_PASSWORD', $secrets.VGPT_DB_PASSWORD, 'Process')
    [Environment]::SetEnvironmentVariable('VGPT_DB_NAME', $DatabaseName, 'Process')
    [Environment]::SetEnvironmentVariable('VGPT_RBAC_TEST_DATABASE', $DatabaseName, 'Process')
    $tool = Join-Path $PSScriptRoot 'bin\Debug\net10.0\Vgpt.RoleTestData.dll'
    if (-not (Test-Path -LiteralPath $tool)) { throw 'Build Vgpt.RoleTestData.csproj before running the seed script.' }
    & dotnet $tool
    if ($LASTEXITCODE -ne 0) { throw "The guarded seeder exited with code $LASTEXITCODE." }
}
finally {
    foreach ($name in $names) { [Environment]::SetEnvironmentVariable($name, $previous[$name], 'Process') }
    $secrets = $null
}
