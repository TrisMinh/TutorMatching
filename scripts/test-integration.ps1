param([switch]$KeepContainers)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$tag = 'tm-test-' + [Guid]::NewGuid().ToString('N').Substring(0,10)
$redisName = "$tag-redis"
$pgName = "$tag-postgres"
$names = @($redisName, $pgName)
$keys = @('TEST_REDIS_CONNECTION','TEST_SCHEDULING_DB','TEST_NOTIFICATION_DB','REQUIRE_INTEGRATION_TESTS')
$previous = @{}
foreach ($key in $keys) { $previous[$key] = [Environment]::GetEnvironmentVariable($key) }
function CheckedDocker([string[]]$Arguments) {
    $result = & docker @Arguments
    if ($LASTEXITCODE -ne 0) { throw "Docker failed: $($Arguments[0])" }
    return $result
}
try {
    Push-Location $repo
    CheckedDocker @('run','-d','--name',$redisName,'--label','tutormatching.integration=true','-p','127.0.0.1::6379','redis:7-alpine') | Out-Null
    CheckedDocker @('run','-d','--name',$pgName,'--label','tutormatching.integration=true','-e','POSTGRES_PASSWORD=integration-only','-p','127.0.0.1::5432','postgres:17-alpine') | Out-Null
    $ready = $false
    for ($i=0; $i -lt 60; $i++) {
        & docker exec $pgName pg_isready -U postgres 2>$null | Out-Null
        if ($LASTEXITCODE -eq 0) { $ready = $true; break }
        Start-Sleep -Seconds 1
    }
    if (-not $ready) { throw 'Isolated PostgreSQL did not become ready.' }
    $redisPort = (CheckedDocker @('port',$redisName,'6379')).Trim().Split(':')[-1]
    $pgPort = (CheckedDocker @('port',$pgName,'5432')).Trim().Split(':')[-1]
    $env:TEST_REDIS_CONNECTION = "127.0.0.1:$redisPort,abortConnect=false"
    $env:TEST_SCHEDULING_DB = "Host=127.0.0.1;Port=$pgPort;Database=postgres;Username=postgres;Password=integration-only"
    $env:TEST_NOTIFICATION_DB = $env:TEST_SCHEDULING_DB
    $env:REQUIRE_INTEGRATION_TESTS = '1'
    & dotnet test TutorMatching.slnx --verbosity minimal --logger 'trx' --results-directory '.logs/integration-tests'
    if ($LASTEXITCODE -ne 0) { throw 'Integration test run failed. See .logs/integration-tests.' }
    Write-Host 'Passed with isolated Redis/PostgreSQL. TRX evidence: .logs/integration-tests'
} finally {
    foreach ($key in $keys) { [Environment]::SetEnvironmentVariable($key, $previous[$key]) }
    if (-not $KeepContainers) {
        foreach ($name in $names) {
            $label = & docker inspect --format '{{index .Config.Labels "tutormatching.integration"}}' $name 2>$null
            if ($LASTEXITCODE -eq 0 -and $label -eq 'true') { & docker rm -f $name | Out-Null }
        }
    } else { Write-Host "Test containers retained: $($names -join ', ')" }
    Pop-Location
}
