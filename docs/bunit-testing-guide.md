# bUnit Testing Guide

## Overview

We use [bUnit](https://bunit.dev/) for testing Blazor components. bUnit provides a fast, reliable way to test Blazor components without requiring a browser.

## Why bUnit?

| Feature | bUnit | Playwright |
|---------|-------|------------|
| **Speed** | Very fast (in-memory) | Slow (browser startup) |
| **Setup** | NuGet package only | Browser installation required |
| **CI/CD** | Works everywhere | Needs browser binaries |
| **Debugging** | Standard .NET debugging | Complex browser debugging |
| **Blazor-specific** | Built for Blazor | Generic web testing |
| **Reliability** | No timing issues | Flaky tests common |

## Writing bUnit Tests

### Basic Structure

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
    }
}
```

### Testing with Parameters

```csharp
[Fact]
public void Component_DisplaysParameter()
{
    // Arrange
    var testValue = "Test Value";

    // Act
    var cut = Render<MyComponent>(parameters => parameters
        .Add(p => p.Title, testValue));

    // Assert
    Assert.Contains(testValue, cut.Markup);
}
```

### Testing User Interactions

```csharp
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
```

### Testing with Services

```csharp
[Fact]
public void Component_UsesInjectedService()
{
    // Arrange
    var mockService = new MockService();
    Services.AddSingleton<IMyService>(mockService);

    // Act
    var cut = Render<MyComponent>();

    // Assert
    Assert.True(mockService.WasCalled);
}
```

## Our Test Structure

### Component Tests (`src/test/Components/`)

Test individual Blazor components:

```
Components/
??? SpecsViewerComponentTests.cs     # Main viewer component
??? ScenarioCardComponentTests.cs    # Scenario display card
??? TryItScenarioComponentTests.cs   # Interactive test runner
```

### Integration Tests (`src/test/Integration/`)

Test component integration with services:

```
Integration/
??? SpecViewerIntegrationTests.cs    # Full scenario execution
```

## Common Patterns

### Finding Elements

```csharp
// By CSS selector
var element = cut.Find("button");
var elements = cut.FindAll(".scenario-card");

// By data-testid (recommended)
var element = cut.Find("[data-testid='run-test']");
```

### Asserting Markup

```csharp
// Contains text
Assert.Contains("Expected Text", cut.Markup);

// Exact match (use with caution)
cut.MarkupMatches("<div>Expected HTML</div>");

// Has element
var button = cut.Find("button");
Assert.NotNull(button);
```

### Handling Async Components

```csharp
[Fact]
public async Task Component_LoadsDataAsync()
{
    // Arrange
    var cut = Render<AsyncComponent>();

    // Wait for rendering to complete
    await cut.InvokeAsync(() => Task.CompletedTask);

    // Assert
    var data = cut.Find("[data-testid='data']");
    Assert.NotNull(data);
}
```

## Tips and Best Practices

### 1. Use BunitContext Base Class

Use `BunitContext` as the base class for your test classes:

```csharp
using Bunit;

public class MyTests : BunitContext { }
```

### 2. Use data-testid Attributes

Make tests resilient to markup changes:

```razor
<button data-testid="run-test">Run</button>
```

```csharp
var button = cut.Find("[data-testid='run-test']");
```

### 3. Test Behavior, Not Implementation

```csharp
// ? Bad - Tests implementation
Assert.Contains("<button class='btn-primary'>", cut.Markup);

// ? Good - Tests behavior
var button = cut.Find("button");
button.Click();
Assert.True(actionWasTriggered);
```

### 4. Keep Tests Focused

```csharp
// ? Bad - Tests too much
[Fact]
public void Component_DoesEverything() { ... }

// ? Good - Focused tests
[Fact]
public void Component_Renders() { ... }

[Fact]
public void Component_HandlesClick() { ... }
```

### 5. Clean Up Resources

bUnit's `BunitContext` implements `IDisposable`:

```csharp
public class MyTests : BunitContext
{
    // Automatically disposed after each test
}
```

## Running Tests

### Command Line

```bash
# All tests
dotnet test

# Component tests only
dotnet test --filter "FullyQualifiedName~Components"

# With detailed output
dotnet test --logger "console;verbosity=detailed"
```

### Visual Studio

- Test Explorer shows all bUnit tests
- Right-click ? Run/Debug tests
- NCrunch works great with bUnit

### GitHub Actions

Tests run automatically on push/PR. No special setup needed!

## Troubleshooting

### Issue: TestContext Obsolete

```
CS0618: 'TestContext' is obsolete: 'Use BunitContext instead.'
```

**Solution:**
```csharp
using Bunit;
public class MyTests : BunitContext { }
```

### Issue: TestContext Ambiguity (Older bUnit versions)

```
CS0104: 'TestContext' is an ambiguous reference between 'Bunit.TestContext' and 'Xunit.TestContext'
```

**Solution:**
```csharp
using Bunit;
public class MyTests : BunitContext { }
```

### Issue: Component Not Found

**Solution:** Check that the component is in the correct namespace and the project reference is added.

### Issue: Markup Doesn't Match

**Solution:** Use `cut.Find()` instead of `cut.MarkupMatches()` for more flexible assertions.

## Examples

See our tests for real-world examples:
- `src/test/Components/SpecsViewerComponentTests.cs`
- `src/test/Components/ScenarioCardComponentTests.cs`
- `src/test/Components/TryItScenarioComponentTests.cs`

## Resources

- [bUnit Documentation](https://bunit.dev/)
- [bUnit GitHub](https://github.com/bUnit-dev/bUnit)
- [Blazor Testing Best Practices](https://docs.microsoft.com/en-us/aspnet/core/blazor/test)

## Migration from Playwright

We migrated from Playwright to bUnit because:
1. ? Faster test execution (10s vs 2-3min)
2. ? No browser installation in CI/CD
3. ? More reliable (no timing issues)
4. ? Better for Blazor-specific testing
5. ? Easier debugging and maintenance

All previous Playwright tests have been converted to bUnit component and integration tests.
