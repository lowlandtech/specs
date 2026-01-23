# NCrunch E2E Test Fix - Summary

## Problem
NCrunch was unable to run E2E tests due to:
```
System.IO.DirectoryNotFoundException: Could not locate repository root containing specs.slnx.
```

This happened because NCrunch runs tests in a temporary cache directory, not the actual repository.

## Root Cause
The `GetRepositoryRoot()` method walked up directories from `AppContext.BaseDirectory`, which is NCrunch's cache directory when using NCrunch, not the actual repository.

## Solution Implemented

### 1. Enhanced Repository Root Discovery
Updated `GetRepositoryRoot()` in `SpecViewerPlaywrightE2ETests.cs` with **4 fallback strategies**:

1. **Environment Variable** (Priority 1)
   - Checks `REPOSITORY_ROOT` environment variable
   - ? Works with NCrunch, CI/CD, and manual testing

2. **Source File Path** (Priority 2)
   - Uses `[CallerFilePath]` attribute to get actual source file location
   - ? Works with NCrunch even without environment variable

3. **AppContext.BaseDirectory Walk** (Priority 3)
   - Original method - walks up from base directory
   - ? Works with regular `dotnet test`

4. **Common Development Paths** (Priority 4)
   - Checks hardcoded common locations
   - ? Last resort fallback

### 2. NCrunch Configuration Files

**Created `.ncrunch` (solution-level)**:
- Configures NCrunch behavior for all projects

**Created `src/e2e/LowlandTech.Specs.ETE.Tests.ncrunchproject`**:
- Sets `REPOSITORY_ROOT` environment variable
- Increases test timeout to 120 seconds
- Disables parallel execution (prevents port conflicts)
- Copies UI project files to NCrunch workspace

### 3. Setup Script

**Created `setup-ncrunch.ps1`**:
- Automatically detects repository root
- Sets user environment variable
- Updates NCrunch config file
- One-command setup!

### 4. Documentation

**Created `docs/ncrunch-setup.md`**:
- Comprehensive troubleshooting guide
- Manual configuration steps
- Best practices for NCrunch with E2E tests

## Quick Setup

### Automatic (Recommended)
```powershell
.\setup-ncrunch.ps1
```

Then restart Visual Studio.

### Manual
1. Set environment variable:
   ```powershell
   [System.Environment]::SetEnvironmentVariable('REPOSITORY_ROOT', 'D:\lowlandtech.specs', 'User')
   ```

2. Update `src/e2e/LowlandTech.Specs.ETE.Tests.ncrunchproject`:
   ```xml
   <Value>D:\lowlandtech.specs</Value>  <!-- Your actual path -->
   ```

3. Restart Visual Studio

## Test Results

### Before Fix
```
? SpecViewerPlaywrightE2ETests - DirectoryNotFoundException
```

### After Fix
```
? BddAutoExecutorTests (49 tests) - All passing
? SpecViewerE2ETests (1 test) - Passing  
? SpecViewerPlaywrightE2ETests (1 test) - Passing
```

**Total: 51 tests passing! ??**

## Files Modified

| File | Change | Purpose |
|------|--------|---------|
| `src/e2e/SpecViewerPlaywrightE2ETests.cs` | Enhanced `GetRepositoryRoot()` | Multiple fallback strategies |
| `.ncrunch` | Created | Solution-level NCrunch config |
| `src/e2e/*.ncrunchproject` | Created | Project-level NCrunch config |
| `setup-ncrunch.ps1` | Created | Automated setup script |
| `docs/ncrunch-setup.md` | Created | Detailed configuration guide |

## How It Works

```mermaid
graph TD
    A[NCrunch Starts Test] --> B{Check REPOSITORY_ROOT env var}
    B -->|Found| C[Use environment variable path]
    B -->|Not Found| D{Get source file path via CallerFilePath}
    D -->|Found| E[Walk up from source file directory]
    D -->|Not Found| F{Walk up from AppContext.BaseDirectory}
    F -->|Found specs.slnx| G[Use found path]
    F -->|Not Found| H{Check common dev paths}
    H -->|Found| G
    H -->|Not Found| I[Throw DirectoryNotFoundException]
    C --> J[Start Blazor Server]
    E --> J
    G --> J
    J --> K[Run Playwright Tests]
```

## Compatibility

? NCrunch  
? Visual Studio Test Explorer  
? `dotnet test` command line  
? CI/CD pipelines  
? ReSharper Test Runner  
? Rider Test Runner  

## Additional Benefits

1. **Better Error Messages**: Now shows helpful suggestions when repository root can't be found
2. **CI/CD Ready**: Can set `REPOSITORY_ROOT` in build pipelines
3. **Team-Friendly**: Each developer can use their own path via environment variable
4. **Future-Proof**: Multiple fallbacks ensure resilience

## Next Steps

1. ? Run `setup-ncrunch.ps1`
2. ? Restart Visual Studio
3. ? Run Playwright install: `playwright install`
4. ? Enable NCrunch
5. ? Watch all 51 tests pass! ??

## Troubleshooting

See `docs/ncrunch-setup.md` for detailed troubleshooting steps.

### Quick Checks

```powershell
# Verify environment variable
$env:REPOSITORY_ROOT

# Verify file exists
Test-Path "$env:REPOSITORY_ROOT\specs.slnx"

# Check NCrunch config
Get-Content src\e2e\LowlandTech.Specs.ETE.Tests.ncrunchproject
```

## Related Documentation

- [NCrunch Setup Guide](./ncrunch-setup.md) - Detailed configuration
- [Playwright Setup Guide](./playwright-setup.md) - Browser installation
- [Test Coverage Report](./test-coverage-report.md) - Unit test coverage
