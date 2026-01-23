$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")

& (Join-Path $repoRoot "infra\local-build.ps1")
& (Join-Path $repoRoot "infra\local-test.ps1")
& (Join-Path $repoRoot "infra\local-deploy.ps1")
