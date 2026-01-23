# GitHub Actions CI/CD Setup

## Overview

This repository uses GitHub Actions for continuous integration and deployment with bUnit for Blazor component testing.

## Workflows

### CI/CD Pipeline (`.github/workflows/ci-cd.yml`)

Comprehensive workflow that includes:
- ? Build on .NET 8, 9, and 10
- ? Unit tests for BDD framework
- ? Integration tests for SpecsViewer
- ? bUnit component tests for Blazor UI
- ? Code coverage reports
- ? NuGet package publishing (on main branch)

## Why bUnit Instead of Playwright?

**bUnit advantages:**
- ? **No browser required** - Tests run in-memory
- ? **Faster** - No browser startup overhead (~2s vs ~30s)
- ? **More reliable** - No network/timing issues
- ? **Better for Blazor** - Built specifically for Blazor components
- ? **Easier CI/CD** - No browser installation needed
- ? **Better debugging** - Standard .NET debugging

**What we test:**
- Component rendering
- User interactions (clicks, inputs)
- Component parameters
- State management
- Service integration

## Workflow Triggers

Workflows run on:
- **Push** to `main` or `develop` branches
- **Pull requests** targeting `main` or `develop`
- **Manual trigger** via GitHub UI (workflow_dispatch)

## Test Structure

```
src/test/
??? Unit/                          # Unit tests for BDD framework
?   ??? Execution/
?       ??? BddAutoExecutorTests.cs
??? Integration/                   # Integration tests
?   ??? SpecViewerIntegrationTests.cs
??? Components/                    # bUnit Blazor component tests
    ??? SpecsViewerComponentTests.cs
    ??? ScenarioCardComponentTests.cs
    ??? TryItScenarioComponentTests.cs
```

## Running Tests

### Locally
```bash
# All tests
dotnet test

# Specific category
dotnet test --filter "FullyQualifiedName~Components"
dotnet test --filter "FullyQualifiedName~Integration"
dotnet test --filter "FullyQualifiedName~Unit"
```

### In CI/CD
Tests run automatically on push/PR. View results in the **Actions** tab.

## Code Coverage

Coverage reports are generated and uploaded as artifacts. For PRs, coverage summary is added as a comment.

## NuGet Publishing

On pushes to `main`, the workflow publishes to NuGet.

### Setup Required
1. Create NuGet API Key at https://www.nuget.org/account/apikeys
2. Add to GitHub Secrets: `NUGET_API_KEY`

## Status Badges

Add to README.md:
```markdown
![CI/CD](https://github.com/YOUR_USERNAME/lowlandtech.specs/actions/workflows/ci-cd.yml/badge.svg)
```

## Performance Metrics

### Typical Workflow Times
- **Checkout**: 5 seconds
- **Setup .NET**: 10 seconds
- **Restore dependencies**: 15 seconds
- **Build**: 20 seconds
- **Run all tests**: 10-15 seconds (bUnit is fast!)

**Total**: ~1-2 minutes (vs 4-5 minutes with Playwright)

## Next Steps

1. ? Commit and push changes
2. ? Check Actions tab to see workflows run
3. ? Add status badges to README
4. ? Configure notifications if desired

## Related Documentation

- [Test Coverage Report](./test-coverage-report.md) - Coverage results
- [NCrunch Setup](./ncrunch-setup.md) - NCrunch configuration
- [bUnit Documentation](https://bunit.dev/) - Official bUnit docs
