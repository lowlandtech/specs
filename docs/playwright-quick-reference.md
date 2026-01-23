# Quick Reference: Playwright Installation Methods

## Local Development

### Windows (PowerShell)
```powershell
# Method 1: Global CLI tool (recommended)
dotnet tool install --global Microsoft.Playwright.CLI
playwright install

# Method 2: Project script
pwsh src\e2e\bin\Debug\net10.0\playwright.ps1 install

# Method 3: Just Chromium
playwright install chromium
```

### Linux/macOS
```bash
# With system dependencies
dotnet tool install --global Microsoft.Playwright.CLI
playwright install --with-deps

# Or using project script
pwsh src/e2e/bin/Debug/net10.0/playwright.ps1 install --with-deps
```

---

## GitHub Actions

### Recommended Approach
```yaml
- name: Install Playwright CLI
  run: dotnet tool install --global Microsoft.Playwright.CLI

- name: Install Playwright browsers
  run: playwright install --with-deps chromium
```

### Alternative: Use Project Script
```yaml
- name: Build E2E project
  run: dotnet build src/e2e/LowlandTech.Specs.ETE.Tests.csproj --configuration Release

- name: Install Playwright browsers
  run: pwsh src/e2e/bin/Release/net10.0/playwright.ps1 install --with-deps
```

### Using Docker Image (No Installation Needed)
```yaml
jobs:
  e2e-tests:
    runs-on: ubuntu-latest
    container:
      image: mcr.microsoft.com/playwright/dotnet:v1.45.0-jammy
    steps:
      - uses: actions/checkout@v4
      - run: dotnet test src/e2e/LowlandTech.Specs.ETE.Tests.csproj
```

---

## NCrunch

Add to `src/e2e/LowlandTech.Specs.ETE.Tests.ncrunchproject`:

```xml
<EnvironmentVariable>
  <Name>REPOSITORY_ROOT</Name>
  <Value>D:\lowlandtech.specs</Value> <!-- Your path -->
</EnvironmentVariable>
```

Or set globally:
```powershell
[System.Environment]::SetEnvironmentVariable('REPOSITORY_ROOT', 'D:\lowlandtech.specs', 'User')
```

---

## Troubleshooting

| Error | Solution |
|-------|----------|
| `Executable doesn't exist at ...` | Run `playwright install` |
| `libgobject-2.0.so.0: not found` | Use `playwright install --with-deps` (Linux) |
| `Could not locate repository root` | Set `REPOSITORY_ROOT` environment variable |
| `Port 62468 already in use` | Kill process: `Get-Process dotnet \| Stop-Process -Force` |

---

## What Gets Installed

```
~/.cache/ms-playwright/         (Linux)
~/Library/Caches/ms-playwright/ (macOS)
%USERPROFILE%\AppData\Local\ms-playwright\ (Windows)
  ??? chromium-1124/
  ?   ??? chrome-win/chrome.exe
  ??? firefox-1234/
  ??? webkit-1456/
```

**Size**: ~500MB per browser

**Chromium only**: ~170MB

---

## Quick Commands

```bash
# Install all browsers
playwright install

# Install specific browser
playwright install chromium
playwright install firefox
playwright install webkit

# With system dependencies (Linux)
playwright install --with-deps

# Check what's installed
playwright install --dry-run

# Uninstall
playwright uninstall
```

---

## CI/CD Environment Variables

```yaml
env:
  REPOSITORY_ROOT: ${{ github.workspace }}  # For E2E tests
  PLAYWRIGHT_BROWSERS_PATH: 0               # Use default cache location
```
