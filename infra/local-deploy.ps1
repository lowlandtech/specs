$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$buildNrPath = Join-Path $repoRoot "infra\BUILDNR"
$packageSource = $env:BAGET_SOURCE
$apiKey = $env:BAGET_API_KEY

if ([string]::IsNullOrWhiteSpace($packageSource))
{
  $packageSource = "http://localhost:5000/v3/index.json"
}

if ([string]::IsNullOrWhiteSpace($apiKey))
{
  $apiKey = "local"
}

$artifacts = Join-Path $repoRoot "artifacts"
$projectPath = Join-Path $repoRoot "src\lib\LowlandTech.Specs.csproj"

if (-not (Test-Path $buildNrPath))
{
  throw "BUILDNR not found. Run infra/local-build.ps1 first."
}

$buildNumber = (Get-Content -Path $buildNrPath -Raw).Trim()
$parsedBuildNr = 0

if (-not [int]::TryParse($buildNumber, [ref]$parsedBuildNr))
{
  throw "BUILDNR must be an integer."
}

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

$newVersion = "{0}.{1}.{2}" -f $versionParts[0], $versionParts[1], $parsedBuildNr
dotnet pack $projectPath -c Release -o $artifacts /p:Version=$newVersion
dotnet nuget push "$artifacts\*.nupkg" -s $packageSource -k $apiKey --skip-duplicate
