using Bunit;
using LowlandTech.Specs.UI.Components;

namespace LowlandTech.Specs.Tests.Components;

/// <summary>
/// bUnit tests for the ScenarioCard component.
/// </summary>
public class ScenarioCardComponentTests : BunitContext
{
    [Fact]
    public void ScenarioCard_DisplaysScenarioLabel()
    {
        // Arrange
        var features = SpecificationService.LoadFeatures();
        var scenario = features.First().UserStories.First().Scenarios.First();

        // Act
        var cut = Render<ScenarioCard>(parameters => parameters
            .Add(p => p.Scenario, scenario));

        // Assert
        var markup = cut.Markup;
        Assert.False(string.IsNullOrWhiteSpace(scenario.ScenarioAttribute.Label));
        Assert.Contains(scenario.ScenarioAttribute.Label!, markup);
    }

    [Fact]
    public void ScenarioCard_DisplaysScenarioId()
    {
        // Arrange
        var features = SpecificationService.LoadFeatures();
        var scenario = features.First().UserStories.First().Scenarios.First();

        // Act
        var cut = Render<ScenarioCard>(parameters => parameters
            .Add(p => p.Scenario, scenario));

        // Assert
        var markup = cut.Markup;
        Assert.False(string.IsNullOrWhiteSpace(scenario.ScenarioAttribute.ScenarioId));
        Assert.Contains(scenario.ScenarioAttribute.ScenarioId!, markup);
    }

    [Fact]
    public void ScenarioCard_DisplaysGherkinSteps()
    {
        // Arrange
        var features = SpecificationService.LoadFeatures();
        var scenario = features.First().UserStories.First().Scenarios.First();

        // Act
        var cut = Render<ScenarioCard>(parameters => parameters
            .Add(p => p.Scenario, scenario));

        // Assert - should contain Gherkin keywords
        var markup = cut.Markup;
        Assert.Contains("Given", markup);
        Assert.Contains("When", markup);
        Assert.Contains("Then", markup);
    }
}
