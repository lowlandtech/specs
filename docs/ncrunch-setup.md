# NCrunch Configuration Guide

## Issue
NCrunch runs tests in a temporary cache directory, which causes issues for E2E tests that need to find the repository root and start the Blazor server.

## Solution

### 1. Automatic Configuration (Recommended)

The project includes NCrunch configuration files:
- `.ncrunch` - Solution-level configuration
- `src/e2e/LowlandTech.Specs.ETE.Tests.ncrunchproject` - Project-level configuration

**Update the environment variable** in `src/e2e/LowlandTech.Specs.ETE.Tests.ncrunchproject`:

```xml
<EnvironmentVariable>
  <Name>REPOSITORY_ROOT</Name>
  <Value>YOUR_ACTUAL_PATH\lowlandtech.specs</Value>  <!-- Update this! -->
</EnvironmentVariable>
```

Replace `YOUR_ACTUAL_PATH\lowlandtech.specs` with your actual repository path.

### 2. Manual Configuration

If you prefer to configure NCrunch manually:

1. **Right-click on the E2E test project** in NCrunch Tests window
2. **Select "Configure selected component(s)"**
3. **Add environment variable**:
   - Name: `REPOSITORY_ROOT`
   - Value: `D:\lowlandtech.specs` (or your actual path)
4. **Set test timeout**: 120 seconds (E2E tests take longer)
5. **Disable parallel execution**: Set "Maximum number of processing threads" to 1
6. **Click OK**

### 3. System Environment Variable (Global)

Set a system-wide environment variable:

**Windows:**
```powershell
[System.Environment]::SetEnvironmentVariable('REPOSITORY_ROOT', 'D:\lowlandtech.specs', 'User')
```

Or via GUI:
1. Win + R ? `sysdm.cpl` ? Advanced ? Environment Variables
2. Add new User variable:
   - Name: `REPOSITORY_ROOT`
   - Value: `D:\lowlandtech.specs`
3. Restart Visual Studio

**Linux/Mac:**
```bash
export REPOSITORY_ROOT=/path/to/lowlandtech.specs
```

Add to `~/.bashrc` or `~/.zshrc` to make it permanent.

## Code Changes

The `GetRepositoryRoot()` method now has multiple fallback strategies:

1. **Environment variable** `REPOSITORY_ROOT` (works with NCrunch)
2. **Source file path** using `CallerFilePath` attribute (works with NCrunch)
3. **AppContext.BaseDirectory** walk-up (works with regular `dotnet test`)
4. **Common development paths** as last resort

## Testing the Fix

### With NCrunch
1. Enable NCrunch
2. Build the solution
3. E2E tests should now appear and run successfully in NCrunch Tests window

### Without NCrunch
```bash
# Regular dotnet test should still work
dotnet test src\e2e\LowlandTech.Specs.ETE.Tests.csproj
```

## Troubleshooting

### Error: "Could not locate repository root"

**Check 1**: Verify environment variable is set
```powershell
$env:REPOSITORY_ROOT
```

**Check 2**: Verify NCrunch project configuration
- Right-click project ? Configure ? Environment Variables

**Check 3**: Update hardcoded path in `.ncrunchproject` file

### Error: "Server startup timeout"

**Solution 1**: Increase timeout in NCrunch
```xml
<TestTimeoutSeconds>180</TestTimeoutSeconds>
```

**Solution 2**: Check if port 62468 is already in use
```powershell
netstat -ano | findstr :62468
```

**Solution 3**: Kill any orphaned dotnet processes
```powershell
Get-Process dotnet | Stop-Process -Force
```

### Error: "Playwright browser not found"

**Solution**: Install browsers (see [playwright-setup.md](./playwright-setup.md))
```bash
playwright install
```

## NCrunch Settings Explained

| Setting | Value | Reason |
|---------|-------|--------|
| `REPOSITORY_ROOT` | Path to repo | Helps find project files |
| `TestTimeoutSeconds` | 120 | E2E tests need more time |
| `MaximumNumberOfProcessors` | 1 | Prevent port conflicts |
| `CopyReferencedAssembliesToWorkspace` | True | Ensure all DLLs are available |
| `AdditionalFilesToInclude` | UI project | Need Blazor files to start server |

## Best Practices

### For Regular Development
- Use NCrunch for unit tests (fast feedback)
- Run E2E tests manually before commits
- Exclude E2E tests from continuous test runs if they're slow

### For CI/CD
- Set `REPOSITORY_ROOT` in build pipeline
- Run E2E tests in a separate job
- Use Docker for consistent environment

## Files Modified

- ? `src/e2e/SpecViewerPlaywrightE2ETests.cs` - Updated `GetRepositoryRoot()` method
- ? `.ncrunch` - Created solution-level config
- ? `src/e2e/LowlandTech.Specs.ETE.Tests.ncrunchproject` - Created project-level config

## Example NCrunch Output

After proper configuration, you should see:
```
? BddAutoExecutorTests (49 tests) - All passing
? SpecViewerE2ETests (1 test) - Passing
? SpecViewerPlaywrightE2ETests (1 test) - Passing
```

Total: 51 tests passing! ??
