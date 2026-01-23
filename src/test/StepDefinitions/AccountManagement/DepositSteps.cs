using LowlandTech.Specs.Attributes;
using LowlandTech.Specs.Execution;

namespace LowlandTech.Specs.Tests.StepDefinitions.AccountManagement;

/// <summary>
/// Step definitions for account deposit scenarios (SPEC0001).
/// These correspond to the Feature file: Features/AccountManagement/Deposit.feature
/// </summary>
public class DepositSteps
{
    // Example state record from the specs library
    public record AccountState
    {
        public decimal Balance { get; set; }
        public string AccountStatus { get; set; } = "Active";
        public int TransactionCount { get; set; }
    }

    // Example reducer/SUT
    public class AccountReducer
    {
        public AccountState Reduce(AccountState state, object action)
        {
            return action switch
            {
                DepositAction deposit => state with 
                { 
                    Balance = state.Balance + deposit.Amount,
                    TransactionCount = state.TransactionCount + 1
                },
                _ => state
            };
        }
    }

    public record DepositAction(decimal Amount);

    // SCENARIO SC01: Manual deposit test
    [Scenario(SpecId = "SPEC0001", UserStory = "US01", ScenarioId = "SC01", 
              Label = "Deposit funds with manual test execution")]
    public class WhenDepositingManually : WhenTestingFor<AccountReducer>
    {
        private AccountState _state = null!;

        [For(StateType = typeof(AccountState))]
        protected override AccountReducer For() => new AccountReducer();

        [Given(Property = "Balance", Operator = "Equals", Value = 100)]
        [Given(Property = "AccountStatus", Operator = "Equals", Value = "Active")]
        protected override void Given()
        {
            // Manual setup - traditional approach
            _state = new AccountState 
            { 
                Balance = 100, 
                AccountStatus = "Active" 
            };
        }

        [When(Action = "depositing funds", ActionType = "DEPOSIT")]
        protected override void When()
        {
            _state = Sut.Reduce(_state, new DepositAction(50));
        }

        [Then(Uat = "01", Comment = "Balance should increase by deposit amount",
              Property = "Balance", Operator = "Equals", Expected = 150)]
        public void ThenBalanceShouldBe150()
        {
            // Manual assertion
            if (_state.Balance != 150)
                throw new InvalidOperationException($"Expected 150, got {_state.Balance}");
        }
    }

    // SCENARIO SC02: Semi-auto deposit test
    [Scenario(SpecId = "SPEC0001", UserStory = "US01", ScenarioId = "SC02",
              Label = "Deposit funds with semi-automatic execution")]
    public class WhenDepositingSemiAuto : WhenTestingFor<AccountReducer>
    {
        private AccountState _state = null!;

        protected override bool AutoExecuteGivens => true;

        [For(StateType = typeof(AccountState))]
        protected override AccountReducer For() => new AccountReducer();

        [Given(Property = "Balance", Operator = "Equals", Value = 100)]
        [Given(Property = "AccountStatus", Operator = "Equals", Value = "Active")]
        protected override void Given()
        {
            // Create the state object first
            _state = new AccountState();
            // AutoExecuteGivens automatically applies the attributes:
            // _state.Balance = 100
            // _state.AccountStatus = "Active"
        }

        [When(Action = "depositing funds", ActionType = "DEPOSIT")]
        protected override void When()
        {
            _state = Sut.Reduce(_state, new DepositAction(50));
        }

        [Then(Uat = "02", Comment = "Balance validation",
              Property = "Balance", Operator = "Equals", Expected = 150)]
        public void ThenBalanceShouldBe150()
        {
            // Manual assertion still works
            if (_state.Balance != 150)
                throw new InvalidOperationException($"Expected 150, got {_state.Balance}");
        }
    }

    // SCENARIO SC03: Full auto deposit test
    [Scenario(SpecId = "SPEC0001", UserStory = "US01", ScenarioId = "SC03",
              Label = "Deposit funds with full automatic execution and validation")]
    public class WhenDepositingFullAuto : WhenTestingFor<AccountReducer>
    {
        private AccountState _state = null!;

        protected override bool AutoExecuteGivens => true;

        [For(StateType = typeof(AccountState))]
        protected override AccountReducer For() => new AccountReducer();

        [Given(Property = "Balance", Operator = "Equals", Value = 100)]
        [Given(Property = "AccountStatus", Operator = "Equals", Value = "Active")]
        protected override void Given()
        {
            _state = new AccountState();
            // Auto-applied by framework
        }

        [When(Action = "depositing funds", ActionType = "DEPOSIT")]
        protected override void When()
        {
            _state = Sut.Reduce(_state, new DepositAction(50));
        }

        [Then(Uat = "03", Comment = "Auto-validated balance and transaction count",
              Property = "Balance", Operator = "Equals", Expected = 150,
              PostconditionProperty = "TransactionCount", PostconditionOperator = "Equals", PostconditionExpected = 1)]
        public void ThenBalanceAndTransactionCountShouldBeCorrect()
        {
            // Auto-validate from attribute - that's it!
            this.AutoValidate();
            // Framework validates:
            // - _state.Balance == 150
            // - _state.TransactionCount == 1
        }
    }

    // SCENARIO SC04: Edge case - zero deposit
    [Scenario(SpecId = "SPEC0001", UserStory = "US01", ScenarioId = "SC04",
              Label = "Deposit zero amount")]
    public class WhenDepositingZero : WhenTestingFor<AccountReducer>
    {
        private AccountState _state = null!;

        protected override bool AutoExecuteGivens => true;

        [For(StateType = typeof(AccountState))]
        protected override AccountReducer For() => new AccountReducer();

        [Given(Property = "Balance", Operator = "Equals", Value = 100)]
        [Given(Property = "AccountStatus", Operator = "Equals", Value = "Active")]
        protected override void Given()
        {
            _state = new AccountState();
        }

        [When(Action = "depositing funds", ActionType = "DEPOSIT")]
        protected override void When()
        {
            _state = Sut.Reduce(_state, new DepositAction(0));
        }

        [Then(Uat = "04", Comment = "Balance unchanged, transaction still recorded",
              Property = "Balance", Operator = "Equals", Expected = 100,
              PostconditionProperty = "TransactionCount", PostconditionOperator = "Equals", PostconditionExpected = 1)]
        public void ThenBalanceShouldBeUnchanged()
        {
            this.AutoValidate();
        }
    }

    // SCENARIO SC05: Edge case - large deposit
    [Scenario(SpecId = "SPEC0001", UserStory = "US01", ScenarioId = "SC05",
              Label = "Deposit large amount")]
    public class WhenDepositingLargeAmount : WhenTestingFor<AccountReducer>
    {
        private AccountState _state = null!;

        protected override bool AutoExecuteGivens => true;

        [For(StateType = typeof(AccountState))]
        protected override AccountReducer For() => new AccountReducer();

        [Given(Property = "Balance", Operator = "Equals", Value = 1000)]
        [Given(Property = "AccountStatus", Operator = "Equals", Value = "Active")]
        protected override void Given()
        {
            _state = new AccountState();
        }

        [When(Action = "depositing funds", ActionType = "DEPOSIT")]
        protected override void When()
        {
            _state = Sut.Reduce(_state, new DepositAction(999999));
        }

        [Then(Uat = "05", Comment = "Large deposit accepted",
              Property = "Balance", Operator = "Equals", Expected = 1000999,
              PostconditionProperty = "TransactionCount", PostconditionOperator = "Equals", PostconditionExpected = 1)]
        public void ThenBalanceShouldIncreaseByLargeAmount()
        {
            this.AutoValidate();
        }
    }
}
