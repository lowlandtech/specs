using LowlandTech.Specs.Attributes;
using LowlandTech.Specs.Execution;

namespace LowlandTech.Specs.Tests.StepDefinitions.Framework;

/// <summary>
/// Step definitions demonstrating the BDD Auto-Execution framework capabilities.
/// These correspond to: Features/Framework/AutoExecution.feature
/// 
/// These tests document how the framework itself works, serving as both
/// documentation and validation of the framework's three execution approaches.
/// </summary>
public class AutoExecutionSteps
{
    // Example domain for framework testing
    public record FrameworkState
    {
        public string TestMode { get; set; } = "Unknown";
        public bool AutoExecuteEnabled { get; set; }
        public int SetupLineCount { get; set; }
        public int AssertionLineCount { get; set; }
    }

    public class FrameworkReducer
    {
        public FrameworkState Reduce(FrameworkState state, object action)
        {
            return action switch
            {
                SetTestModeAction setMode => state with { TestMode = setMode.Mode },
                EnableAutoExecuteAction => state with { AutoExecuteEnabled = true },
                CountSetupLinesAction count => state with { SetupLineCount = count.Lines },
                CountAssertionLinesAction count => state with { AssertionLineCount = count.Lines },
                _ => state
            };
        }
    }

    public record SetTestModeAction(string Mode);
    public record EnableAutoExecuteAction;
    public record CountSetupLinesAction(int Lines);
    public record CountAssertionLinesAction(int Lines);

    // APPROACH 1: Manual test execution
    [Scenario(SpecId = "FRAMEWORK", UserStory = "FW01", ScenarioId = "MANUAL",
              Label = "Manual test execution with traditional assertions")]
    public class WhenUsingManualExecution : WhenTestingFor<FrameworkReducer>
    {
        private FrameworkState _state = null!;

        [For(StateType = typeof(FrameworkState))]
        protected override FrameworkReducer For() => new FrameworkReducer();

        [Given(Property = "TestMode", Operator = "Equals", Value = "Manual")]
        [Given(Property = "AutoExecuteEnabled", Operator = "Equals", Value = false)]
        [Given(Property = "SetupLineCount", Operator = "Equals", Value = 10)]
        [Given(Property = "AssertionLineCount", Operator = "Equals", Value = 5)]
        protected override void Given()
        {
            // Manual setup - developer writes all initialization code
            _state = new FrameworkState
            {
                TestMode = "Manual",
                AutoExecuteEnabled = false,
                SetupLineCount = 10,
                AssertionLineCount = 5
            };
        }

        [When(Action = "executing test", ActionType = "MANUAL_TEST")]
        protected override void When()
        {
            // Simulate test execution
            _state = Sut.Reduce(_state, new SetTestModeAction("Manual"));
        }

        [Then(Uat = "FW-MANUAL-01", Comment = "Full control with manual assertions",
              Property = "TestMode", Operator = "Equals", Expected = "Manual")]
        public void ThenHasFullControl()
        {
            // Manual assertion - traditional approach
            if (_state.TestMode != "Manual")
                throw new InvalidOperationException("Expected Manual mode");
                
            if (_state.SetupLineCount != 10)
                throw new InvalidOperationException("Expected 10 setup lines");
        }
    }

    // APPROACH 2: Semi-automatic execution
    [Scenario(SpecId = "FRAMEWORK", UserStory = "FW01", ScenarioId = "SEMIAUTO",
              Label = "Semi-automatic execution with auto-applied Givens")]
    public class WhenUsingSemiAutoExecution : WhenTestingFor<FrameworkReducer>
    {
        private FrameworkState _state = null!;

        protected override bool AutoExecuteGivens => true;

        [For(StateType = typeof(FrameworkState))]
        protected override FrameworkReducer For() => new FrameworkReducer();

        [Given(Property = "TestMode", Operator = "Equals", Value = "SemiAuto")]
        [Given(Property = "AutoExecuteEnabled", Operator = "Equals", Value = true)]
        [Given(Property = "SetupLineCount", Operator = "Equals", Value = 3)]
        [Given(Property = "AssertionLineCount", Operator = "Equals", Value = 5)]
        protected override void Given()
        {
            // Only need to create the state object
            _state = new FrameworkState();
            // Framework auto-applies all Given attributes
            // Less boilerplate code!
        }

        [When(Action = "executing test", ActionType = "SEMIAUTO_TEST")]
        protected override void When()
        {
            _state = Sut.Reduce(_state, new SetTestModeAction("SemiAuto"));
        }

        [Then(Uat = "FW-SEMI-01", Comment = "Reduced setup, manual assertions",
              Property = "TestMode", Operator = "Equals", Expected = "SemiAuto")]
        public void ThenHasReducedSetup()
        {
            // Still writing manual assertions, but setup is cleaner
            if (_state.TestMode != "SemiAuto")
                throw new InvalidOperationException("Expected SemiAuto mode");
                
            if (_state.SetupLineCount != 3)
                throw new InvalidOperationException("Expected 3 setup lines");
        }
    }

    // APPROACH 3: Full automatic execution
    [Scenario(SpecId = "FRAMEWORK", UserStory = "FW01", ScenarioId = "FULLAUTO",
              Label = "Full automatic execution with attribute-driven validation")]
    public class WhenUsingFullAutoExecution : WhenTestingFor<FrameworkReducer>
    {
        private FrameworkState _state = null!;

        protected override bool AutoExecuteGivens => true;

        [For(StateType = typeof(FrameworkState))]
        protected override FrameworkReducer For() => new FrameworkReducer();

        [Given(Property = "TestMode", Operator = "Equals", Value = "FullAuto")]
        [Given(Property = "AutoExecuteEnabled", Operator = "Equals", Value = true)]
        [Given(Property = "SetupLineCount", Operator = "Equals", Value = 1)]
        [Given(Property = "AssertionLineCount", Operator = "Equals", Value = 0)]
        protected override void Given()
        {
            _state = new FrameworkState();
            // Auto-applied by framework
        }

        [When(Action = "executing test", ActionType = "FULLAUTO_TEST")]
        protected override void When()
        {
            _state = Sut.Reduce(_state, new SetTestModeAction("FullAuto"));
        }

        [Then(Uat = "FW-FULL-01", Comment = "Minimal code, declarative validation",
              Property = "TestMode", Operator = "Equals", Expected = "FullAuto",
              PostconditionProperty = "SetupLineCount", PostconditionOperator = "Equals", PostconditionExpected = 1)]
        public void ThenIsFullyDeclarative()
        {
            // That's it! One line for all validations
            this.AutoValidate();
            // Framework validates:
            // - _state.TestMode == "FullAuto"
            // - _state.SetupLineCount == 1
        }
    }

    // SCENARIO: Multiple postconditions
    [Scenario(SpecId = "FRAMEWORK", UserStory = "FW01", ScenarioId = "MULTIPOST",
              Label = "Auto-execution with multiple postconditions")]
    public class WhenUsingMultiplePostconditions : WhenTestingFor<FrameworkReducer>
    {
        private FrameworkState _state = null!;

        protected override bool AutoExecuteGivens => true;

        [For(StateType = typeof(FrameworkState))]
        protected override FrameworkReducer For() => new FrameworkReducer();

        [Given(Property = "TestMode", Operator = "Equals", Value = "Complex")]
        [Given(Property = "AutoExecuteEnabled", Operator = "Equals", Value = true)]
        protected override void Given()
        {
            _state = new FrameworkState();
        }

        [When(Action = "executing complex test", ActionType = "COMPLEX_TEST")]
        protected override void When()
        {
            _state = Sut.Reduce(_state, new SetTestModeAction("Complex"));
            _state = Sut.Reduce(_state, new CountSetupLinesAction(1));
            _state = Sut.Reduce(_state, new CountAssertionLinesAction(0));
        }

        [Then(Uat = "FW-MULTI-01", Comment = "Multiple outcomes validated declaratively",
              Property = "TestMode", Operator = "Equals", Expected = "Complex",
              PostconditionProperty = "AutoExecuteEnabled", PostconditionOperator = "Equals", PostconditionExpected = true)]
        public void ThenAllConditionsValidated()
        {
            // All postconditions checked with one call
            this.AutoValidate();
        }
    }
}
