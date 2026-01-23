# GitHub Actions CI/CD Setup for Playwright Tests

## Overview

This repository includes GitHub Actions workflows that automatically run tests, including Playwright E2E tests with proper browser installation.

## Workflows Created

### 1. Full CI/CD Pipeline (`ci-cd.yml`)
Comprehensive workflow that includes:
- ? Build on .NET 8, 9, and 10
- ? Unit tests
- ? E2E tests with Playwright
- ? Code coverage reports
- ? NuGet package publishing (on main branch)

### 2. Playwright-Only Tests (`playwright-tests.yml`)
Focused workflow for E2E tests:
- ? Faster execution
- ? Playwright browser installation
- ? Test result artifacts
- ? Screenshot capture on failure

## Key Playwright Installation Steps

### Method 1: Global CLI Tool (Recommended)

```yaml
- name: Install Playwright CLI
  run: dotnet tool install --global Microsoft.Playwright.CLI

- name: Install Playwright browsers
  run: playwright install --with-deps chromium
```

**Why `--with-deps`?**
- Installs system dependencies (libnss3, libatk, etc.) required on Linux
- Not needed on Windows/macOS runners

### Method 2: Using Built Project Script

```yaml
- name: Install Playwright browsers
  run: pwsh src/e2e/bin/Release/net10.0/playwright.ps1 install --with-deps
```

This uses the PowerShell script that comes with the Microsoft.Playwright package.

### Method 3: Docker Container (Alternative)

```yaml
runs-on: ubuntu-latest
container:
  image: mcr.microsoft.com/playwright/dotnet:v1.45.0-jammy
```

Uses pre-built container with browsers already installed.

## Environment Variables

Both workflows set:

```yaml
env:
  REPOSITORY_ROOT: ${{ github.workspace }}
```

This ensures the E2E tests can find the repository root (needed for starting the Blazor server).

## Workflow Triggers

Both workflows run on:
- **Push** to `main` or `develop` branches
- **Pull requests** targeting `main` or `develop`
- **Manual trigger** via GitHub UI (workflow_dispatch)

## Artifacts

### Test Results
All workflows upload test results:
```yaml
- name: Upload test results
  uses: actions/upload-artifact@v4
  if: always()
  with:
    name: test-results
    path: '**/TestResults/**'
```

Access via: Actions ? Workflow Run ? Artifacts

### Screenshots on Failure
Playwright workflow captures screenshots when tests fail:
```yaml
- name: Upload Playwright screenshots (on failure)
  uses: actions/upload-artifact@v4
  if: failure()
  with:
    name: playwright-screenshots
    path: screenshots/
```

## Code Coverage

The full CI/CD pipeline includes code coverage:

1. **Collect coverage**: `dotnet test --collect:"XPlat Code Coverage"`
2. **Generate report**: Uses ReportGenerator action
3. **PR comment**: Automatically adds coverage summary to PRs

Coverage reports available as artifacts after each run.

## NuGet Publishing

The full CI/CD workflow publishes to NuGet on pushes to `main`:

### Setup Required

1. **Create NuGet API Key**:
   - Go to https://www.nuget.org/account/apikeys
   - Create new API key with "Push" permission

2. **Add to GitHub Secrets**:
   - Go to: Repository ? Settings ? Secrets and variables ? Actions
   - Add secret: `NUGET_API_KEY`

The workflow will skip publishing if the secret isn't set.

## Running Workflows Locally

### Using Act (GitHub Actions Local Runner)

```bash
# Install act
choco install act

# Run the Playwright workflow
act -j playwright-tests

# Run with secrets
act -j playwright-tests --secret REPOSITORY_ROOT="D:\lowlandtech.specs"
```

### Using Docker

```bash
# Pull Playwright image
docker pull mcr.microsoft.com/playwright/dotnet:v1.45.0-jammy

# Run tests in container
docker run -v ${PWD}:/workspace -w /workspace \
  mcr.microsoft.com/playwright/dotnet:v1.45.0-jammy \
  dotnet test src/e2e/LowlandTech.Specs.ETE.Tests.csproj
```

## Troubleshooting

### Issue: Playwright browsers not found

**Solution**: Ensure the workflow includes:
```yaml
- name: Install Playwright browsers
  run: playwright install --with-deps chromium
```

### Issue: System dependencies missing (Linux)

**Error**: `libgobject-2.0.so.0: cannot open shared object file`

**Solution**: Use `--with-deps` flag:
```yaml
run: playwright install --with-deps
```

Or use the Playwright Docker image.

### Issue: Repository root not found

**Solution**: Set environment variable:
```yaml
env:
  REPOSITORY_ROOT: ${{ github.workspace }}
```

### Issue: Test timeout

**Solution**: Increase timeout:
```yaml
jobs:
  playwright-tests:
    timeout-minutes: 15  # Default is 360 (6 hours)
```

Or in the test:
```csharp
private static readonly TimeSpan ServerStartupTimeout = TimeSpan.FromSeconds(120);
```

### Issue: Port already in use

GitHub Actions runners are clean, but if running locally:
```bash
# Kill process using port 62468
netstat -ano | findstr :62468
taskkill /PID <pid> /F
```

## Best Practices

### 1. Browser Selection

**Install only what you need**:
```yaml
# Just Chromium (fastest)
playwright install chromium

# All browsers
playwright install --with-deps
```

### 2. Caching

Speed up workflows with caching:
```yaml
- name: Cache Playwright browsers
  uses: actions/cache@v3
  with:
    path: ~/.cache/ms-playwright
    key: playwright-${{ runner.os }}-${{ hashFiles('**/LowlandTech.Specs.ETE.Tests.csproj') }}
```

### 3. Parallel Execution

Run jobs in parallel:
```yaml
jobs:
  unit-tests:
    runs-on: ubuntu-latest
    # ...
  
  e2e-tests:
    runs-on: ubuntu-latest
    needs: unit-tests  # Only run after unit tests pass
    # ...
```

### 4. Matrix Strategy

Test on multiple OS:
```yaml
jobs:
  test:
    strategy:
      matrix:
        os: [ubuntu-latest, windows-latest, macos-latest]
    runs-on: ${{ matrix.os }}
```

## Monitoring

### Status Badges

Add to README.md:
```markdown
![CI/CD](https://github.com/lowlandtech/specs/actions/workflows/ci-cd.yml/badge.svg)
![E2E Tests](https://github.com/lowlandtech/specs/actions/workflows/playwright-tests.yml/badge.svg)
```

### Notifications

Configure in GitHub:
- Settings ? Notifications ? Actions
- Choose email/webhook notifications

## Performance Optimization

### Current Timings (Estimated)
- **Unit tests**: ~30 seconds
- **E2E tests**: ~2-3 minutes
- **Full pipeline**: ~5-7 minutes

### Optimization Tips

1. **Separate workflows**: Unit tests don't need Playwright
2. **Use caching**: Cache NuGet packages and browsers
3. **Parallel jobs**: Run independent tests concurrently
4. **Skip on docs changes**: Add path filters
   ```yaml
   on:
     push:
       paths-ignore:
         - '**.md'
         - 'docs/**'
   ```

## Files in This Setup

| File | Purpose |
|------|---------|
| `.github/workflows/ci-cd.yml` | Full CI/CD pipeline |
| `.github/workflows/playwright-tests.yml` | Playwright E2E tests only |
| `docs/github-actions-setup.md` | This documentation |
| `src/e2e/SpecViewerPlaywrightE2ETests.cs` | E2E tests with Playwright |

## Example Workflow Run Output

```
? Setup .NET 10
? Restore dependencies
? Build solution
? Install Playwright CLI
? Install Playwright browsers
  ? Downloading Chromium 1124... done
  ? Installing system dependencies... done
? Run E2E tests
  ? LowlandTech.Specs.ETE.Tests.SpecViewerPlaywrightE2ETests
    ? SpecsViewer_DefaultUseCaseData_PassesAllScenarios (2.3s)
? Upload test results
```

## Next Steps

1. ? Commit the workflow files
2. ? Push to GitHub
3. ? Check Actions tab to see workflows run
4. ? Add status badges to README
5. ? Configure notifications if desired

## Related Documentation

- [Playwright Setup](./playwright-setup.md) - Local installation
- [NCrunch Setup](./ncrunch-setup.md) - NCrunch configuration
- [Test Coverage Report](./test-coverage-report.md) - Coverage results
