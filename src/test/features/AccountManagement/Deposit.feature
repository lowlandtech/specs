@SPEC0001 @AccountManagement @Banking
Feature: Account Deposit
  As a bank account holder
  I want to deposit funds into my account
  So that my balance increases accordingly

  Background:
    Given the account reducer system is initialized

  @US01 @SC01 @Manual
  Scenario: Deposit funds with manual test execution
    Given the account has a balance of 100
    And the account status is "Active"
    When depositing funds of 50
    Then the balance should be 150

  @US01 @SC02 @SemiAuto
  Scenario: Deposit funds with semi-automatic execution
    Given the account has a balance of 100
    And the account status is "Active"
    When depositing funds of 50
    Then the balance should be 150

  @US01 @SC03 @FullAuto
  Scenario: Deposit funds with full automatic execution and validation
    Given the account has a balance of 100
    And the account status is "Active"
    When depositing funds of 50
    Then the balance should be 150
    And the transaction count should be 1

  @US01 @SC04 @EdgeCase
  Scenario: Deposit zero amount
    Given the account has a balance of 100
    And the account status is "Active"
    When depositing funds of 0
    Then the balance should be 100
    And the transaction count should be 1

  @US01 @SC05 @EdgeCase
  Scenario: Deposit large amount
    Given the account has a balance of 1000
    And the account status is "Active"
    When depositing funds of 999999
    Then the balance should be 1000999
    And the transaction count should be 1
