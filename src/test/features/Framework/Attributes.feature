@Framework @Metadata
Feature: Specification Attributes
  As a test author
  I want to use attributes to define test metadata and behavior
  So that tests are self-documenting, traceable, and executable

  Background:
    Given the LowlandTech.Specs framework is available
    And I am writing BDD tests in C#

  @Scenario @Traceability
  Scenario: Scenario attribute provides comprehensive test metadata
    Given a test class decorated with [Scenario] attribute
    When the attribute includes SpecId "SPEC0001"
    And the attribute includes UserStory "US01"
    And the attribute includes ScenarioId "SC01"
    And the attribute includes Label "Manual deposit test"
    Then the test is fully traceable to requirements
    And metadata can be extracted for reporting
    And ToString() produces valid Gherkin tags
    And xUnit can discover and run the test

  @Given @Preconditions
  Scenario: Given attribute defines declarative preconditions
    Given a test method with [Given] attributes
    When Given attribute specifies Property "Balance"
    And Given attribute specifies Operator "Equals"
    And Given attribute specifies Value 100
    Then the precondition is clearly documented
    And ToString() produces "Given Balance Equals 100"
    And the framework can auto-apply when AutoExecuteGivens is true
    And the attribute is discoverable via reflection

  @Given @MultipleGivens
  Scenario: Multiple Given attributes for complex preconditions
    Given a test method with multiple [Given] attributes
    When first Given specifies Property "Balance" with Value 100
    And second Given specifies Property "AccountStatus" with Value "Active"
    And third Given specifies Property "TransactionCount" with Value 0
    Then all preconditions are documented
    And ToString() produces multiple "And" lines
    And AutoExecuteGivens applies all attributes in order

  @When @Actions
  Scenario: When attribute describes the action under test
    Given a test method with [When] attribute
    When When attribute specifies Action "depositing funds"
    And When attribute specifies ActionType "DEPOSIT"
    Then the action under test is clearly documented
    And ToString() produces "When depositing funds (DEPOSIT)"
    And the test intention is explicit
    And the action type enables categorization

  @Then @Postconditions @UAT
  Scenario: Then attribute defines postconditions with UAT tracking
    Given a test method with [Then] attribute
    When Then attribute specifies Uat "01"
    And Then attribute specifies Comment "Balance should increase"
    And Then attribute specifies Property "Balance"
    And Then attribute specifies Operator "Equals"
    And Then attribute specifies Expected 150
    Then the expected outcome is clearly documented
    And ToString() produces "#UAT-01: Balance should increase"
    And ToString() produces "Then Balance Equals 150"
    And the framework can auto-validate with AutoValidate()
    And the test is tagged with [Trait("UAT", "01")]

  @Then @MultiplePostconditions
  Scenario: Then attribute with primary and secondary postconditions
    Given a test method with [Then] attribute
    When Then attribute specifies Property "Balance" with Expected 150
    And Then attribute specifies PostconditionProperty "TransactionCount"
    And Then attribute specifies PostconditionOperator "Equals"
    And Then attribute specifies PostconditionExpected 1
    Then multiple outcomes can be validated
    And ToString() produces "Then Balance Equals 150"
    And ToString() produces "And TransactionCount Equals 1"
    And AutoValidate() checks both conditions
    And complex assertions are declaratively defined

  @For @StateManagement
  Scenario: For attribute defines state type and reducer
    Given a For method with [For] attribute
    When For attribute specifies StateType typeof(AccountState)
    Then the state shape is documented
    And ToString() produces "# For: AccountState"
    And the framework knows which state type to expect
    And the SUT (System Under Test) is initialized

  @Gherkin @Output
  Scenario: Attributes produce valid Gherkin output
    Given a complete test class with all attributes
    When calling ToString() on the Scenario
    Then the output contains tags like "@SPEC0001 @US01 @SC01"
    And the output contains "Scenario: [Label]"
    And the output contains "# For: [StateType]"
    And the output contains Given/When/Then steps
    And the output is valid Gherkin syntax
    And the output can be used for documentation
