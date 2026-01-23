$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$buildNrPath = Join-Path $repoRoot "infra\BUILDNR"
$projectPath = Join-Path $repoRoot "src\lib\LowlandTech.Specs.csproj"

if (-not (Test-Path $buildNrPath))
{
  Set-Content -Path $buildNrPath -Value "0" -Encoding ascii
}

$currentBuildNr = (Get-Content -Path $buildNrPath -Raw).Trim()
$parsedBuildNr = 0

if (-not [int]::TryParse($currentBuildNr, [ref]$parsedBuildNr))
{
  throw "BUILDNR must be an integer."
}

$nextBuildNr = $parsedBuildNr + 1
Set-Content -Path $buildNrPath -Value $nextBuildNr -Encoding ascii

$projectXml = [xml](Get-Content -Path $projectPath -Raw)
$versionNode = $projectXml.Project.PropertyGroup.Version | Select-Object -First 1

if ([string]::IsNullOrWhiteSpace($versionNode))
{
  throw "Version element not found in $projectPath"
}

$versionParts = $versionNode.Split(".")

if ($versionParts.Length -lt 2)
{
  throw "Version must have at least major and minor parts in $projectPath"
}

$newVersion = "{0}.{1}.{2}" -f $versionParts[0], $versionParts[1], $nextBuildNr
dotnet build (Join-Path $repoRoot "specs.slnx") -c Release /p:Version=$newVersion
