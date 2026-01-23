# Playwright Installation Guide

## Issue
Playwright E2E tests require browser binaries to be installed after adding the NuGet package.

## Solution

### Option 1: Using Playwright CLI (Recommended)

1. **Install the Playwright CLI tool globally**:
   ```bash
   dotnet tool install --global Microsoft.Playwright.CLI
   ```
   
   Or update if already installed:
   ```bash
   dotnet tool update --global Microsoft.Playwright.CLI
   ```

2. **Install browsers** (Chromium, Firefox, WebKit):
   ```bash
   playwright install
   ```

3. **Verify installation**:
   ```bash
   playwright install-deps  # Installs system dependencies (Linux only)
   ```

### Option 2: Using PowerShell Script

After building the E2E project, run:

```powershell
pwsh src\e2e\bin\Debug\net10.0\playwright.ps1 install
```

Or for other configurations:
```powershell
pwsh src\e2e\bin\Release\net10.0\playwright.ps1 install
```

### Option 3: Programmatic Installation

Add this to your test setup (one-time):

```csharp
using Microsoft.Playwright;

// In a test or setup method
[OneTimeSetUp]  // or [AssemblyInitialize] for MSTest
public static async Task InstallPlaywright()
{
    var exitCode = Microsoft.Playwright.Program.Main(new[] { "install" });
    if (exitCode != 0)
    {
        throw new Exception("Playwright installation failed");
    }
}
```

## Verify Installation

Run the E2E tests to verify:

```bash
dotnet test src\e2e\LowlandTech.Specs.ETE.Tests.csproj
```

## Common Issues

### Issue: "Browser executable not found"
**Solution**: Run `playwright install` again

### Issue: "Could not find browsers"
**Solution**: Check that browsers are installed in the correct location:
- Windows: `%USERPROFILE%\AppData\Local\ms-playwright`
- Linux: `~/.cache/ms-playwright`
- macOS: `~/Library/Caches/ms-playwright`

### Issue: E2E tests timeout
**Solution**: 
1. Increase timeout in test:
   ```csharp
   private static readonly TimeSpan ServerStartupTimeout = TimeSpan.FromSeconds(120);
   ```
2. Ensure the Blazor app starts correctly
3. Check firewall/antivirus isn't blocking localhost

## Test Structure

Your E2E tests:
- **src\e2e\SpecViewerE2ETests.cs** - HttpClient-based tests
- **src\e2e\SpecViewerPlaywrightE2ETests.cs** - Browser automation tests

Both should pass after Playwright installation.

## Running Tests

```bash
# All tests (unit + E2E)
dotnet test

# Only unit tests
dotnet test src\test\LowlandTech.Specs.Tests.csproj

# Only E2E tests  
dotnet test src\e2e\LowlandTech.Specs.ETE.Tests.csproj

# Specific test
dotnet test --filter "SpecViewerPlaywrightE2ETests"

# With detailed output
dotnet test --logger "console;verbosity=detailed"
```

## CI/CD Integration

For GitHub Actions or other CI:

```yaml
- name: Install Playwright browsers
  run: pwsh src/e2e/bin/Debug/net10.0/playwright.ps1 install
  
# Or
- name: Install Playwright
  run: dotnet tool install --global Microsoft.Playwright.CLI
  
- name: Install browsers
  run: playwright install --with-deps
```

## Current Status

? Playwright NuGet package installed (v1.45.0)
? Playwright CLI tool installed
? Browsers need to be installed (run `playwright install`)
? E2E tests will pass after browser installation

## Next Steps

1. Run `playwright install` in terminal
2. Run `dotnet test` to verify all tests pass
3. Check code coverage - should be near 100% for BddAutoExecutor.cs
