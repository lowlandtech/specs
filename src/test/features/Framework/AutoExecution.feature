@Framework @TestExecution
Feature: BDD Auto-Execution Framework
  As a developer using the LowlandTech.Specs framework
  I want to write tests using different execution approaches
  So that I can choose between manual control and auto-execution based on my needs

  Background:
    Given the LowlandTech.Specs framework is available
    And xUnit v3 is configured

  @Manual @Approach1
  Scenario: Manual test execution with traditional assertions
    Given a test class inheriting from WhenTestingFor
    And manual Given methods that initialize state
    And manual When methods that execute actions
    And manual Then methods with explicit assertions
    When the test is executed
    Then I have full control over the test flow
    And I can debug each step individually
    And I write traditional xUnit assertions

  @SemiAuto @Approach2
  Scenario: Semi-automatic execution with auto-applied Givens
    Given a test class with AutoExecuteGivens set to true
    And Given attributes that define initial state properties
    When the test is executed
    Then the framework automatically applies Given attributes to state
    And I can still write manual assertions in Then methods
    And my setup code is reduced
    And preconditions are declaratively defined

  @FullAuto @Approach3
  Scenario: Full automatic execution with attribute-driven validation
    Given a test class with AutoExecuteGivens set to true
    And Then attributes with property validations
    And Then attributes with postcondition validations
    When the test is executed
    And I call AutoValidate() in the Then method
    Then the framework automatically validates all Then attributes
    And the test is fully declarative
    And no manual assertions are needed
    And complex validations are attribute-driven

  @FullAuto @MultiplePostconditions
  Scenario: Auto-execution with multiple postconditions
    Given a test class with AutoExecuteGivens set to true
    And Then attribute with Property and Expected values
    And Then attribute with PostconditionProperty and PostconditionExpected
    When the test is executed
    And I call AutoValidate()
    Then both the primary and postcondition validations are checked
    And all properties are validated automatically
