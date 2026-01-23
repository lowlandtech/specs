# LowlandTech.Specs.Tests

Unit and integration tests for the LowlandTech.Specs BDD framework.

## Project Structure

```
src/test/
??? Features/                      # Gherkin .feature files (documentation)
?   ??? AccountManagement/
?   ?   ??? Deposit.feature       # Account deposit scenarios (SPEC0001)
?   ??? Framework/
?       ??? AutoExecution.feature # Framework execution modes
?       ??? Attributes.feature    # Attribute system documentation
?
??? StepDefinitions/              # C# test implementations
?   ??? AccountManagement/
?   ?   ??? DepositSteps.cs      # Deposit scenario implementations
?   ??? Framework/
?       ??? AutoExecutionSteps.cs # Framework testing scenarios
?
??? README.md                     # This file
```

## Conventions

### Feature Files (`Features/`)

- **Purpose**: Living documentation written in Gherkin syntax
- **Audience**: Business stakeholders, product owners, QA, developers
- **Location**: Organized by domain area (AccountManagement, Framework, etc.)
- **Naming**: `PascalCase.feature` (e.g., `Deposit.feature`)
- **Tags**: Use `@SpecId`, `@UserStory`, `@ScenarioId` for traceability

**Example**:
```gherkin
@SPEC0001 @AccountManagement
Feature: Account Deposit
  As a bank account holder
  I want to deposit funds
  So that my balance increases

  @US01 @SC01
  Scenario: Deposit funds with manual test execution
    Given the account has a balance of 100
    When depositing funds of 50
    Then the balance should be 150
```

### Step Definitions (`StepDefinitions/`)

- **Purpose**: Executable C# implementations of scenarios
- **Audience**: Developers
- **Location**: Mirrors `Features/` folder structure
- **Naming**: `{Feature}Steps.cs` (e.g., `DepositSteps.cs`)
- **Classes**: Inner classes decorated with `[Scenario]` attribute
- **Methods**: `Given()`, `When()`, `Then*()` with appropriate attributes

**Example**:
```csharp
[Scenario(SpecId = "SPEC0001", UserStory = "US01", ScenarioId = "SC01", 
          Label = "Deposit funds with manual test execution")]
public class WhenDepositingManually : WhenTestingFor<AccountReducer>
{
    private AccountState _state = null!;

    [For(StateType = typeof(AccountState))]
    protected override AccountReducer For() => new AccountReducer();

    [Given(Property = "Balance", Operator = "Equals", Value = 100)]
    protected override void Given()
    {
        _state = new AccountState { Balance = 100 };
    }

    [When(Action = "depositing funds", ActionType = "DEPOSIT")]
    protected override void When()
    {
        _state = Sut.Reduce(_state, new DepositAction(50));
    }

    [Then(Uat = "01", Property = "Balance", Expected = 150)]
    public void ThenBalanceShouldBe150()
    {
        if (_state.Balance != 150)
            throw new InvalidOperationException($"Expected 150, got {_state.Balance}");
    }
}
```

## Tagging Strategy

| Tag Pattern | Purpose | Example |
|------------|---------|---------|
| `@SPEC####` | Specification ID | `@SPEC0001` |
| `@US##` | User Story | `@US01` |
| `@SC##` | Scenario ID within story | `@SC01` |
| `@{Domain}` | Domain area | `@AccountManagement`, `@Framework` |
| `@Manual` | Manual test approach | Tests with manual assertions |
| `@SemiAuto` | Semi-automatic tests | AutoExecuteGivens enabled |
| `@FullAuto` | Full auto tests | AutoValidate() used |
| `@EdgeCase` | Edge case testing | Boundary conditions |

## Test Execution

### Run All Tests
```bash
dotnet test
```

### Run Tests by Tag (via xUnit traits)
```bash
# Run specific UAT tests
dotnet test --filter "UAT=01"

# Run specific spec
dotnet test --filter "FullyQualifiedName~SPEC0001"
```

### Generate Gherkin Output

```csharp
var scenario = new WhenDepositingManually();
Console.WriteLine(scenario.ToString());
```

Output:
```gherkin
@SPEC0001 @US01 @SC01
Scenario: Deposit funds with manual test execution
  # For: AccountState
  Given Balance Equals 100
  When depositing funds (DEPOSIT)
  #UAT-01: Balance should increase
  Then Balance Equals 150
```

## Framework Approaches

### 1. Manual (Traditional)
- **When to use**: Full control needed, complex scenarios
- **Setup**: Manual state initialization
- **Assertions**: Traditional `if` statements or xUnit asserts
- **Example**: `WhenDepositingManually`

### 2. Semi-Automatic
- **When to use**: Reduce boilerplate, keep manual assertions
- **Setup**: `AutoExecuteGivens = true`, attributes applied automatically
- **Assertions**: Manual in `Then*()` methods
- **Example**: `WhenDepositingSemiAuto`

### 3. Full Automatic
- **When to use**: Maximize declarative style, simple validations
- **Setup**: `AutoExecuteGivens = true`
- **Assertions**: `this.AutoValidate()` - attributes checked automatically
- **Example**: `WhenDepositingFullAuto`

## Adding New Tests

1. **Create Feature File** in `Features/{Domain}/`
   - Write Gherkin scenarios
   - Add appropriate tags
   - Define Given/When/Then steps

2. **Create Step Definitions** in `StepDefinitions/{Domain}/`
   - Create `{Feature}Steps.cs`
   - Implement scenario classes inheriting `WhenTestingFor<T>`
   - Add `[Scenario]`, `[Given]`, `[When]`, `[Then]` attributes
   - Choose execution approach (Manual/Semi/Full)

3. **Run Tests**
   ```bash
   dotnet test --filter "FullyQualifiedName~{YourScenario}"
   ```

4. **Verify Gherkin Output**
   - Ensure `ToString()` produces valid Gherkin
   - Check tags and traceability

## Best Practices

? **DO**:
- Mirror folder structure between `Features/` and `StepDefinitions/`
- Use descriptive scenario labels
- Tag scenarios for traceability
- Include UAT IDs in `[Then]` attributes
- Document preconditions with `[Given]` attributes
- Use AutoValidate() for simple assertions
- Keep feature files as living documentation

? **DON'T**:
- Mix domains in the same feature file
- Skip tagging scenarios
- Forget to update feature files when changing tests
- Use AutoValidate() without AutoExecuteGivens
- Hardcode values - use attributes for documentation

## References

- [Framework README](../lib/README.md) - Core framework documentation
- [UI README](../ui/README.md) - Blazor visualization app
- [BddAutoExecutionExample](../lib/Examples/BddAutoExecutionExample.cs) - Example implementations
