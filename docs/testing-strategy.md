# bUnit Testing Guide

## Overview

We use integration tests rather than isolated bUnit component tests for the SpecsViewer. This approach is simpler and tests the actual user experience.

## Test Structure

```
src/test/
??? Unit/                          # 49 unit tests for BDD framework
?   ??? Execution/
?       ??? BddAutoExecutorTests.cs
??? Integration/                   # Integration tests for SpecsViewer
    ??? SpecViewerIntegrationTests.cs
```

## Integration Test Approach

Instead of testing individual Blazor components with bUnit, we test the complete scenario execution flow:

```csharp
[Fact]
public void SpecsViewer_AllScenarios_ExecuteSuccessfully()
{
    // Arrange
    var features = SpecificationService.LoadFeatures();
    var scenarios = features
        .SelectMany(feature => feature.UserStories)
        .SelectMany(userStory => userStory.Scenarios)
        .ToList();

    // Assert we have scenarios to test
    Assert.NotEmpty(scenarios);

    // Act & Assert - each scenario should execute successfully
    foreach (var scenario in scenarios)
    {
        var jsonData = TestRunner.GetExampleJson(scenario);
        var result = TestRunner.ExecuteScenario(scenario, jsonData);

        Assert.True(result.Success, 
            $"Scenario '{scenario.ClassName}' failed: {result.ErrorMessage}");
    }
}
```

**Benefits:**
- ? Tests the full scenario execution flow
- ? No mocking required - uses actual services
- ? No test IDs needed in components
- ? More realistic - tests what users actually see
- ? Simpler - fewer dependencies to manage
- ? Faster - no browser required (unlike Playwright)

## Why Not bUnit Component Tests?

We migrated from Playwright to integration tests (not bUnit component tests) because:

1. **Blazor components are tightly integrated** - Mocking services adds complexity
2. **Test IDs would clutter the UI** - We'd need `data-testid` everywhere
3. **Integration tests are sufficient** - They verify the entire flow works
4. **Maintenance is easier** - Fewer test files to update when components change

## When to Use bUnit Component Tests

Consider bUnit component tests for:
- **Reusable UI components** (buttons, modals, etc.)
- **Interactive widgets** with complex state
- **Form validation** that needs isolated testing
- **Components with multiple render paths** based on parameters

## bUnit Example (If Needed)

If you need to add component tests later:

```csharp
using Bunit;

public class MyComponentTests : BunitContext
{
    [Fact]
    public void Component_Renders_Successfully()
    {
        // Act
        var cut = Render<MyComponent>();

        // Assert
        Assert.NotNull(cut);
        Assert.Contains("Expected Text", cut.Markup);
    }
    
    [Fact]
    public void Button_Click_TriggersAction()
    {
        // Arrange
        var cut = Render<MyComponent>();
        var button = cut.Find("button");

        // Act
        button.Click();

        // Assert
        var result = cut.Find("[data-testid='result']");
        Assert.NotNull(result);
    }
}
```

## Running Tests

```bash
# All tests (unit + integration)
dotnet test

# Integration tests only
dotnet test --filter "FullyQualifiedName~Integration"

# With detailed output
dotnet test --logger "console;verbosity=detailed"
```

## Migration from Playwright

We migrated from Playwright to integration tests because:
1. ? **10x faster** - No browser startup (10s vs 2-3min)
2. ? **No dependencies** - No browser installation required
3. ? **More reliable** - No timing/network issues
4. ? **Easier debugging** - Standard .NET debugging
5. ? **Simpler CI/CD** - Works everywhere with just `dotnet test`

## Resources

- [Integration Test Example](../src/test/Integration/SpecViewerIntegrationTests.cs)
- [bUnit Documentation](https://bunit.dev/) - For component testing if needed
- [xUnit Documentation](https://xunit.net/)

## Summary

For the SpecsViewer project:
- **Use integration tests** for scenario execution validation
- **Use unit tests** for BddAutoExecutor logic
- **Skip component tests** unless testing isolated, reusable components

This keeps the test suite simple, fast, and maintainable! ??
