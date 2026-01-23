using Bunit;
using LowlandTech.Specs.UI.Components;
using BunitTestContext = Bunit.TestContext;

namespace LowlandTech.Specs.Tests.Components;

/// <summary>
/// bUnit tests for the TryItScenario interactive component.
/// </summary>
public class TryItScenarioComponentTests : BunitTestContext
{
    [Fact]
    public void TryItScenario_Renders_WithScenario()
    {
        // Arrange
        var features = SpecificationService.LoadFeatures();
        var scenario = features.First().UserStories.First().Scenarios.First();

        // Act
        var cut = RenderComponent<TryItScenario>(parameters => parameters
            .Add(p => p.Scenario, scenario));

        // Assert
        Assert.NotNull(cut);
    }

    [Fact]
    public void TryItScenario_DisplaysRunButton()
    {
        // Arrange
        var features = SpecificationService.LoadFeatures();
        var scenario = features.First().UserStories.First().Scenarios.First();

        // Act
        var cut = RenderComponent<TryItScenario>(parameters => parameters
            .Add(p => p.Scenario, scenario));

        // Assert
        var runButton = cut.Find("[data-testid='run-test']");
        Assert.NotNull(runButton);
    }

    [Fact]
    public void TryItScenario_RunButton_Click_ExecutesTest()
    {
        // Arrange
        var features = SpecificationService.LoadFeatures();
        var scenario = features.First().UserStories.First().Scenarios.First();

        var cut = RenderComponent<TryItScenario>(parameters => parameters
            .Add(p => p.Scenario, scenario));

        var runButton = cut.Find("[data-testid='run-test']");

        // Act
        runButton.Click();

        // Assert - result should be displayed
        var result = cut.Find("[data-testid='test-result']");
        Assert.NotNull(result);
    }
}
