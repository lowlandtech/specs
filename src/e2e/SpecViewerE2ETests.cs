using LowlandTech.Specs.UI.Components;

namespace LowlandTech.Specs.ETE.Tests;

public class SpecViewerE2ETests
{
    [Fact]
    public void SpecsViewer_DefaultUseCaseData_PassesAllScenarios()
    {
        var features = SpecificationService.LoadFeatures();

        var scenarios = features
            .SelectMany(feature => feature.UserStories)
            .SelectMany(userStory => userStory.Scenarios)
            .ToList();

        Assert.NotEmpty(scenarios);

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
