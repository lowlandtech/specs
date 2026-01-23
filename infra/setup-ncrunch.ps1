# NCrunch Setup Script for LowlandTech.Specs
# Run this script to configure environment variables for E2E tests

$repoRoot = $PSScriptRoot
$configFile = Join-Path $repoRoot "src\e2e\LowlandTech.Specs.ETE.Tests.ncrunchproject"

Write-Host "=== NCrunch E2E Test Setup ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "Repository Root: $repoRoot" -ForegroundColor Green
Write-Host ""

# Option 1: Set User Environment Variable
Write-Host "Option 1: Set User Environment Variable (Recommended)" -ForegroundColor Yellow
Write-Host "This will work across all terminals and NCrunch sessions."
Write-Host ""
$setEnvVar = Read-Host "Set REPOSITORY_ROOT environment variable? (Y/n)"

if ($setEnvVar -ne 'n' -and $setEnvVar -ne 'N') {
    [System.Environment]::SetEnvironmentVariable('REPOSITORY_ROOT', $repoRoot, 'User')
    Write-Host "? Environment variable set: REPOSITORY_ROOT=$repoRoot" -ForegroundColor Green
    Write-Host "  Note: Restart Visual Studio for changes to take effect" -ForegroundColor Yellow
} else {
    Write-Host "Skipped environment variable setup" -ForegroundColor Gray
}

Write-Host ""

# Option 2: Update NCrunch config file
Write-Host "Option 2: Update NCrunch Project Configuration" -ForegroundColor Yellow
Write-Host "This updates the .ncrunchproject file with your repo path."
Write-Host ""
$updateConfig = Read-Host "Update NCrunch config file? (Y/n)"

if ($updateConfig -ne 'n' -and $updateConfig -ne 'N') {
    if (Test-Path $configFile) {
        $content = Get-Content $configFile -Raw
        $updatedContent = $content -replace '<Value>.*?\\lowlandtech\.specs</Value>', "<Value>$repoRoot</Value>"
        
        Set-Content $configFile $updatedContent -NoNewline
        Write-Host "? NCrunch config updated: $configFile" -ForegroundColor Green
    } else {
        Write-Host "? Config file not found: $configFile" -ForegroundColor Red
    }
} else {
    Write-Host "Skipped NCrunch config update" -ForegroundColor Gray
}

Write-Host ""
Write-Host "=== Setup Complete ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "1. Restart Visual Studio (if you set the environment variable)"
Write-Host "2. Install Playwright browsers: playwright install"
Write-Host "3. Enable NCrunch and run tests"
Write-Host ""
Write-Host "For more information, see: docs/ncrunch-setup.md" -ForegroundColor Cyan
