#!/usr/bin/env pwsh

<#
.SYNOPSIS
    Sets up GitHub Actions workflows for the LowlandTech.Specs repository
    
.DESCRIPTION
    This script helps set up GitHub Actions with Playwright browser installation.
    It verifies the workflow files and provides next steps.
    
.EXAMPLE
    .\setup-github-actions.ps1
#>

$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "=== GitHub Actions Setup for LowlandTech.Specs ===" -ForegroundColor Cyan
Write-Host ""

# Check if .github/workflows directory exists
$workflowDir = ".github/workflows"
if (-not (Test-Path $workflowDir)) {
    Write-Host "? Workflow directory not found: $workflowDir" -ForegroundColor Red
    exit 1
}

Write-Host "? Workflow directory found" -ForegroundColor Green

# Check for workflow files
$cicdWorkflow = Join-Path $workflowDir "ci-cd.yml"
$playwrightWorkflow = Join-Path $workflowDir "playwright-tests.yml"

$filesFound = 0

if (Test-Path $cicdWorkflow) {
    Write-Host "? Found: ci-cd.yml" -ForegroundColor Green
    $filesFound++
} else {
    Write-Host "? Missing: ci-cd.yml" -ForegroundColor Yellow
}

if (Test-Path $playwrightWorkflow) {
    Write-Host "? Found: playwright-tests.yml" -ForegroundColor Green
    $filesFound++
} else {
    Write-Host "? Missing: playwright-tests.yml" -ForegroundColor Yellow
}

Write-Host ""

if ($filesFound -eq 0) {
    Write-Host "? No workflow files found!" -ForegroundColor Red
    Write-Host "  Make sure the workflow files were created properly." -ForegroundColor Yellow
    exit 1
}

# Check if running in a git repository
if (-not (Test-Path ".git")) {
    Write-Host "?  Not a git repository" -ForegroundColor Yellow
    Write-Host "  Initialize git first: git init" -ForegroundColor Gray
    Write-Host ""
} else {
    Write-Host "? Git repository detected" -ForegroundColor Green
    
    # Check for uncommitted workflow files
    $status = git status --porcelain .github/workflows/ 2>$null
    if ($status) {
        Write-Host ""
        Write-Host "?? Uncommitted workflow files detected:" -ForegroundColor Yellow
        git status --short .github/workflows/
        Write-Host ""
    }
}

# Summary
Write-Host ""
Write-Host "=== Next Steps ===" -ForegroundColor Cyan
Write-Host ""

Write-Host "1. Commit the workflow files:" -ForegroundColor Yellow
Write-Host "   git add .github/workflows/*.yml" -ForegroundColor Gray
Write-Host "   git commit -m `"Add GitHub Actions workflows with Playwright`"" -ForegroundColor Gray
Write-Host ""

Write-Host "2. Push to GitHub:" -ForegroundColor Yellow
Write-Host "   git push origin develop" -ForegroundColor Gray
Write-Host ""

Write-Host "3. View workflow runs:" -ForegroundColor Yellow
Write-Host "   https://github.com/YOUR_USERNAME/lowlandtech.specs/actions" -ForegroundColor Gray
Write-Host ""

Write-Host "4. (Optional) Add NuGet API key secret:" -ForegroundColor Yellow
Write-Host "   Settings ? Secrets and variables ? Actions ? New secret" -ForegroundColor Gray
Write-Host "   Name: NUGET_API_KEY" -ForegroundColor Gray
Write-Host "   Value: <your-nuget-api-key>" -ForegroundColor Gray
Write-Host ""

Write-Host "5. Add status badge to README.md:" -ForegroundColor Yellow
Write-Host "   See: docs/github-badges.md" -ForegroundColor Gray
Write-Host ""

# Check for Playwright installation locally
Write-Host ""
Write-Host "=== Local Playwright Setup ===" -ForegroundColor Cyan
Write-Host ""

$playwrightInstalled = $false
try {
    $null = playwright --version 2>$null
    $playwrightInstalled = $true
    Write-Host "? Playwright CLI is installed" -ForegroundColor Green
} catch {
    Write-Host "? Playwright CLI not installed" -ForegroundColor Yellow
}

if (-not $playwrightInstalled) {
    Write-Host ""
    Write-Host "To install Playwright locally:" -ForegroundColor Yellow
    Write-Host "   dotnet tool install --global Microsoft.Playwright.CLI" -ForegroundColor Gray
    Write-Host "   playwright install" -ForegroundColor Gray
}

Write-Host ""
Write-Host "=== Documentation ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "  ?? Setup Guide:        docs/github-actions-setup.md" -ForegroundColor Gray
Write-Host "  ?? Quick Reference:    docs/playwright-quick-reference.md" -ForegroundColor Gray
Write-Host "  ?? Status Badges:      docs/github-badges.md" -ForegroundColor Gray
Write-Host "  ?? Complete Summary:   docs/github-actions-summary.md" -ForegroundColor Gray
Write-Host ""

Write-Host "=== Setup Complete! ===" -ForegroundColor Green
Write-Host ""
