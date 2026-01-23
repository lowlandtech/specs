$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
dotnet test (Join-Path $repoRoot "specs.slnx") -c Release
