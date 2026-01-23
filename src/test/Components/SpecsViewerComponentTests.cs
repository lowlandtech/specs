using Bunit;
using LowlandTech.Specs.UI.Components;
using BunitTestContext = Bunit.TestContext;

namespace LowlandTech.Specs.Tests.Components;

/// <summary>
/// bUnit tests for Blazor components in the SpecsViewer.
/// These replace Playwright E2E tests with faster, more reliable component tests.
/// </summary>
public class SpecsViewerComponentTests : BunitTestContext
{
    [Fact]
    public void SpecsViewer_Renders_Successfully()
    {
        // Act
        var cut = RenderComponent<SpecsViewer>();

        // Assert
        Assert.NotNull(cut);
        Assert.NotEmpty(cut.Markup);
    }

    [Fact]
    public void SpecsViewer_LoadsFeatures_DisplaysScenariosCount()
    {
        // Act
        var cut = RenderComponent<SpecsViewer>();

        // Assert - should contain scenario cards
        var scenarioCards = cut.FindAll("[data-testid='scenario-card']");
        Assert.NotEmpty(scenarioCards);
    }

    [Fact]
    public void SpecsViewer_DisplaysAllScenarios_FromExamples()
    {
        // Arrange
        var features = SpecificationService.LoadFeatures();
        var expectedScenarioCount = features
            .SelectMany(f => f.UserStories)
            .SelectMany(us => us.Scenarios)
            .Count();

        // Act
        var cut = RenderComponent<SpecsViewer>();

        // Assert
        var scenarioCards = cut.FindAll("[data-testid='scenario-card']");
        Assert.Equal(expectedScenarioCount, scenarioCards.Count);
    }
}
