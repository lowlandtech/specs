using LowlandTech.Specs.UI.Components;

namespace LowlandTech.Specs.Tests.Integration;

/// <summary>
/// Integration tests for the SpecsViewer testing all scenarios execute successfully.
/// Moved from E2E project - doesn't require Playwright, just tests the TestRunner.
/// </summary>
public class SpecViewerIntegrationTests
{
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

            Assert.True(result.Success, BuildFailureMessage(scenario, result));
        }
    }

    private static string BuildFailureMessage(ScenarioInfo scenario, TestExecutionResult result)
    {
        if (string.IsNullOrWhiteSpace(result.ErrorMessage))
        {
            return $"Scenario '{scenario.ClassName}' ({scenario.ScenarioAttribute.ScenarioId}) failed without an error message.";
        }

        return $"Scenario '{scenario.ClassName}' ({scenario.ScenarioAttribute.ScenarioId}) failed: {result.ErrorMessage}";
    }
}
