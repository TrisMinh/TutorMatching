param([switch]$KeepStack)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$project = 'tm-acceptance-' + [Guid]::NewGuid().ToString('N').Substring(0,10)
$scratch = Join-Path $repo ".logs/$project"
New-Item -ItemType Directory -Path $scratch -Force | Out-Null
$environment = Join-Path $scratch 'test.env'
@'
JWT_SIGNING_KEY=acceptance-only-signing-key-never-use-in-production-12345
LOCAL_ADMIN_PASSWORD=acceptance-only-password
RABBITMQ_USER=acceptance
RABBITMQ_PASSWORD=acceptance-only-password
EMAIL_PROVIDER=mailpit
'@ | Set-Content -LiteralPath $environment -Encoding utf8
$composeArgs = @('compose','--env-file',$environment,'-p',$project,'-f','compose.yaml','-f','compose.acceptance.yaml')
try {
    Push-Location $repo
    & docker @composeArgs up -d --build --wait --wait-timeout 180 gateway mailpit
    if ($LASTEXITCODE -ne 0) { throw 'Acceptance stack failed to start.' }
    $gatewayPort = (& docker @composeArgs port gateway 8080).Trim().Split(':')[-1]
    $mailPort = (& docker @composeArgs port mailpit 8025).Trim().Split(':')[-1]
    & python scripts/verify-acceptance.py --base "http://127.0.0.1:$gatewayPort" --mail "http://127.0.0.1:$mailPort" --project $project --env-file $environment --output "$scratch/results.json"
    if ($LASTEXITCODE -ne 0) { throw 'Acceptance checks failed. See stack logs and results.' }
    Write-Host "Acceptance evidence: $scratch/results.json"
} finally {
    & docker @composeArgs logs --no-color --tail 150 notification-service gateway 2>&1 | Set-Content -LiteralPath "$scratch/services.log"
    # Destructive cleanup is limited to the newly generated acceptance project.
    if (-not $KeepStack -and $project -match '^tm-acceptance-[0-9a-f]{10}$') {
        & docker @composeArgs down --volumes --remove-orphans
    } else { Write-Host "Acceptance stack retained: $project" }
    Pop-Location
}
