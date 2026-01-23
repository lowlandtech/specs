namespace LowlandTech.Specs.Tests.Unit.Execution;

using System;
using LowlandTech.Specs.Attributes;
using LowlandTech.Specs.Execution;
using Xunit;

/// <summary>
/// Comprehensive unit tests for BddAutoExecutor to ensure full code coverage.
/// </summary>
public class BddAutoExecutorTests
{
    #region Test Classes and Supporting Types

    public record TestState
    {
        public decimal Balance { get; set; }
        public string Status { get; set; } = "Active";
        public int Count { get; set; }
        public DateTime? LastUpdated { get; set; }
        public bool IsActive { get; set; }
        public string? NullableString { get; set; }
    }

    public class TestReducer
    {
        public TestState Reduce(TestState state, object action) => state;
    }

    // Simplified test helper that doesn't use WhenTestingFor
    public class SimpleTestWithState
    {
        private TestState _state = null!;

        public SimpleTestWithState()
        {
            _state = new TestState();
        }

        [For(StateType = typeof(TestState))]
        public TestReducer For() => new TestReducer();

        [Given(Property = "Balance", Operator = "Equals", Value = 100)]
        [Given(Property = "Status", Operator = "Equals", Value = "Active")]
        public void Given()
        {
            _state = new TestState();
        }

        public void When() { }

        [Then(Uat = "01", Property = "Balance", Operator = "Equals", Expected = 150)]
        public void ThenBalance() { }

        [Then(Uat = "02", Property = "Balance", Operator = "Equals", Expected = 150,
              PostconditionProperty = "Count", PostconditionOperator = "Equals", PostconditionExpected = 1)]
        public void ThenBalanceWithPostcondition() { }

        [Then(Uat = "03", Property = "Balance", Operator = "NotEquals", Expected = 0)]
        public void ThenNotEquals() { }

        [Then(Uat = "04", Property = "Balance", Operator = "GreaterThan", Expected = 50)]
        public void ThenGreaterThan() { }

        [Then(Uat = "05", Property = "Balance", Operator = "GreaterThanOrEquals", Expected = 150)]
        public void ThenGreaterThanOrEquals() { }

        [Then(Uat = "06", Property = "Balance", Operator = "LessThan", Expected = 200)]
        public void ThenLessThan() { }

        [Then(Uat = "07", Property = "Balance", Operator = "LessThanOrEquals", Expected = 150)]
        public void ThenLessThanOrEquals() { }

        [Then(Uat = "08", Property = "Status", Operator = "Contains", Expected = "Act")]
        public void ThenContains() { }

        [Then(Uat = "09", Property = "NullableString", Operator = "IsNull", Expected = null)]
        public void ThenIsNull() { }

        [Then(Uat = "10", Property = "Status", Operator = "IsNotNull", Expected = null)]
        public void ThenIsNotNull() { }

        public void ThenNoAttribute() { }

        public TestState GetState() => _state;
        public void SetState(TestState state) => _state = state;
    }

    public class SimpleTestWithStateProperty
    {
        public TestState State { get; set; } = null!;

        public SimpleTestWithStateProperty()
        {
            State = new TestState();
        }

        [For(StateType = typeof(TestState))]
        public TestReducer For() => new TestReducer();

        [Given(Property = "Balance", Value = 50)]
        public void Given()
        {
            State = new TestState();
        }
    }

    public class SimpleTestWithTypedField
    {
        private TestState myCustomState = null!;

        public SimpleTestWithTypedField()
        {
            myCustomState = new TestState();
        }

        [For(StateType = typeof(TestState))]
        public TestReducer For() => new TestReducer();

        [Given(Property = "Balance", Value = 75)]
        public void Given()
        {
            myCustomState = new TestState();
        }

        public TestState GetCustomState() => myCustomState;
    }

    public class SimpleTestWithNoState
    {
        [For(StateType = typeof(TestState))]
        public TestReducer For() => new TestReducer();

        [Given(Property = "Balance", Value = 100)]
        public void Given() { }

        [Then(Uat = "01", Property = "Balance", Expected = 100)]
        public void ThenShouldFail() { }
    }

    public class SimpleTestWithoutForAttribute
    {
        private TestState _state = null!;

        public SimpleTestWithoutForAttribute()
        {
            _state = new TestState();
        }

        public TestReducer For() => new TestReducer();

        [Given(Property = "Balance", Value = 100)]
        public void Given()
        {
            _state = new TestState();
        }
    }

    public class SimpleTestWithPublicField
    {
        public class StateWithField
        {
            public decimal Balance;
            public string Status = "Active";
        }

        private StateWithField _state = null!;

        public SimpleTestWithPublicField()
        {
            _state = new StateWithField();
        }

        [For(StateType = typeof(StateWithField))]
        public TestReducer For() => new TestReducer();

        [Given(Property = "Balance", Value = 100)]
        [Given(Property = "Status", Value = "Pending")]
        public void Given()
        {
            _state = new StateWithField();
        }

        public StateWithField GetState() => _state;
    }

    #endregion


    #region AutoApplyGivens Tests

    [Fact]
    public void AutoApplyGivens_WithStateField_AppliesAttributes()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();

        // Act
        BddAutoExecutor.AutoApplyGivens(test);

        // Assert
        var state = test.GetState();
        Assert.Equal(100m, state.Balance);
        Assert.Equal("Active", state.Status);
    }

    [Fact]
    public void AutoApplyGivens_WithStateProperty_AppliesAttributes()
    {
        // Arrange
        var test = new SimpleTestWithStateProperty();
        test.Given();

        // Act
        BddAutoExecutor.AutoApplyGivens(test);

        // Assert
        Assert.Equal(50m, test.State.Balance);
    }

    [Fact]
    public void AutoApplyGivens_WithTypedField_AppliesAttributesByFindingStateType()
    {
        // Arrange
        var test = new SimpleTestWithTypedField();
        test.Given();

        // Act
        BddAutoExecutor.AutoApplyGivens(test);

        // Assert
        Assert.Equal(75m, test.GetCustomState().Balance);
    }

    [Fact]
    public void AutoApplyGivens_WithPublicField_AppliesAttributes()
    {
        // Arrange
        var test = new SimpleTestWithPublicField();
        test.Given();

        // Act
        BddAutoExecutor.AutoApplyGivens(test);

        // Assert
        var state = test.GetState();
        Assert.Equal(100m, state.Balance);
        Assert.Equal("Pending", state.Status);
    }

    [Fact]
    public void AutoApplyGivens_WithNoState_DoesNotThrow()
    {
        // Arrange
        var test = new SimpleTestWithNoState();

        // Act & Assert - should not throw
        BddAutoExecutor.AutoApplyGivens(test);
    }

    [Fact]
    public void AutoApplyGivens_WithNullInstance_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => BddAutoExecutor.AutoApplyGivens(null!));
    }

    #endregion


    #region AutoValidate Tests

    [Fact]
    public void AutoValidate_EqualsOperator_ValidatesSuccessfully()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();
        BddAutoExecutor.AutoApplyGivens(test);
        test.SetState(test.GetState() with { Balance = 150 });

        // Act & Assert - should not throw
        BddAutoExecutor.AutoValidate(test, nameof(SimpleTestWithState.ThenBalance));
    }

    [Fact]
    public void AutoValidate_NotEqualsOperator_ValidatesSuccessfully()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();
        BddAutoExecutor.AutoApplyGivens(test);
        test.SetState(test.GetState() with { Balance = 100 });

        // Act & Assert - should not throw
        BddAutoExecutor.AutoValidate(test, nameof(SimpleTestWithState.ThenNotEquals));
    }

    [Fact]
    public void AutoValidate_GreaterThanOperator_ValidatesSuccessfully()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();
        BddAutoExecutor.AutoApplyGivens(test);
        test.SetState(test.GetState() with { Balance = 100 });

        // Act & Assert - should not throw
        BddAutoExecutor.AutoValidate(test, nameof(SimpleTestWithState.ThenGreaterThan));
    }

    [Fact]
    public void AutoValidate_GreaterThanOrEqualsOperator_ValidatesSuccessfully()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();
        BddAutoExecutor.AutoApplyGivens(test);
        test.SetState(test.GetState() with { Balance = 150 });

        // Act & Assert - should not throw
        BddAutoExecutor.AutoValidate(test, nameof(SimpleTestWithState.ThenGreaterThanOrEquals));
    }

    [Fact]
    public void AutoValidate_LessThanOperator_ValidatesSuccessfully()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();
        BddAutoExecutor.AutoApplyGivens(test);
        test.SetState(test.GetState() with { Balance = 150 });

        // Act & Assert - should not throw
        BddAutoExecutor.AutoValidate(test, nameof(SimpleTestWithState.ThenLessThan));
    }

    [Fact]
    public void AutoValidate_LessThanOrEqualsOperator_ValidatesSuccessfully()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();
        BddAutoExecutor.AutoApplyGivens(test);
        test.SetState(test.GetState() with { Balance = 150 });

        // Act & Assert - should not throw
        BddAutoExecutor.AutoValidate(test, nameof(SimpleTestWithState.ThenLessThanOrEquals));
    }

    [Fact]
    public void AutoValidate_ContainsOperator_ValidatesSuccessfully()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();
        BddAutoExecutor.AutoApplyGivens(test);

        // Act & Assert - should not throw
        BddAutoExecutor.AutoValidate(test, nameof(SimpleTestWithState.ThenContains));
    }

    [Fact]
    public void AutoValidate_IsNullOperator_ValidatesSuccessfully()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();
        BddAutoExecutor.AutoApplyGivens(test);
        test.SetState(test.GetState() with { NullableString = null });

        // Act & Assert - should not throw
        BddAutoExecutor.AutoValidate(test, nameof(SimpleTestWithState.ThenIsNull));
    }

    [Fact]
    public void AutoValidate_IsNotNullOperator_ValidatesSuccessfully()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();
        BddAutoExecutor.AutoApplyGivens(test);

        // Act & Assert - should not throw
        BddAutoExecutor.AutoValidate(test, nameof(SimpleTestWithState.ThenIsNotNull));
    }

    [Fact]
    public void AutoValidate_WithPostcondition_ValidatesBothConditions()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();
        BddAutoExecutor.AutoApplyGivens(test);
        test.SetState(test.GetState() with { Balance = 150, Count = 1 });

        // Act & Assert - should not throw
        BddAutoExecutor.AutoValidate(test, nameof(SimpleTestWithState.ThenBalanceWithPostcondition));
    }

    [Fact]
    public void AutoValidate_WithFailedAssertion_ThrowsInvalidOperationException()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();
        BddAutoExecutor.AutoApplyGivens(test);
        test.SetState(test.GetState() with { Balance = 100 }); // Expected is 150

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            BddAutoExecutor.AutoValidate(test, nameof(SimpleTestWithState.ThenBalance)));
        
        Assert.Contains("Then assertion failed", ex.Message);
        Assert.Contains("Balance", ex.Message);
    }

    [Fact]
    public void AutoValidate_WithNoThenAttribute_DoesNotThrow()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();

        // Act & Assert - should not throw
        BddAutoExecutor.AutoValidate(test, nameof(SimpleTestWithState.ThenNoAttribute));
    }

    [Fact]
    public void AutoValidate_WithNoState_ThrowsInvalidOperationException()
    {
        // Arrange
        var test = new SimpleTestWithNoState();

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            BddAutoExecutor.AutoValidate(test, nameof(SimpleTestWithNoState.ThenShouldFail)));
        
        Assert.Contains("no state object found", ex.Message);
    }

    [Fact]
    public void AutoValidate_WithNullInstance_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => 
            BddAutoExecutor.AutoValidate(null!, "method"));
    }

    [Fact]
    public void AutoValidate_WithNullMethodName_ThrowsArgumentNullException()
    {
        // Arrange
        var test = new SimpleTestWithState();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => 
            BddAutoExecutor.AutoValidate(test, null!));
    }

    [Fact]
    public void AutoValidate_WithInvalidMethodName_ThrowsInvalidOperationException()
    {
        // Arrange
        var test = new SimpleTestWithState();

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            BddAutoExecutor.AutoValidate(test, "NonExistentMethod"));
        
        Assert.Contains("not found", ex.Message);
    }

    #endregion


    #region GetStateType Tests

    [Fact]
    public void GetStateType_WithForAttribute_ReturnsStateType()
    {
        // Arrange
        var test = new SimpleTestWithState();

        // Act
        var stateType = BddAutoExecutor.GetStateType(test);

        // Assert
        Assert.Equal(typeof(TestState), stateType);
    }

    [Fact]
    public void GetStateType_WithoutForAttribute_ReturnsNull()
    {
        // Arrange
        var test = new SimpleTestWithoutForAttribute();

        // Act
        var stateType = BddAutoExecutor.GetStateType(test);

        // Assert
        Assert.Null(stateType);
    }

    [Fact]
    public void GetStateType_WithNullInstance_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => 
            BddAutoExecutor.GetStateType(null!));
    }

    #endregion

    #region Type Conversion Tests

    [Fact]
    public void AutoApplyGivens_WithIntToDecimalConversion_ConvertsSuccessfully()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();

        // Act
        BddAutoExecutor.AutoApplyGivens(test);

        // Assert
        Assert.Equal(100m, test.GetState().Balance);
    }

    [Fact]
    public void AutoValidate_WithIntToDecimalComparison_ConvertsAndValidates()
    {
        // Arrange
        var test = new SimpleTestWithState();
        test.Given();
        BddAutoExecutor.AutoApplyGivens(test);
        test.SetState(test.GetState() with { Balance = 150 });

        // Act & Assert - should convert int 150 to decimal for comparison
        BddAutoExecutor.AutoValidate(test, nameof(SimpleTestWithState.ThenBalance));
    }

    #endregion

    #region Edge Cases

    [Fact]
    public void AutoApplyGivens_WithNullValue_HandlesGracefully()
    {
        // Test class with nullable property
        var test = new SimpleTestWithState();
        test.Given();
        test.SetState(test.GetState() with { NullableString = "test" });

        // This would require a Given attribute with Value = null
        // which is handled in the ApplyGivenCondition method
        BddAutoExecutor.AutoApplyGivens(test);
    }

    #endregion
}

