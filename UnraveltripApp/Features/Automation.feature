Feature: Automation Page Forms
  As a visitor to the Unravel Trip website
  I want to interact with the automation practice forms
  So that I can demonstrate my test automation skills

  Scenario: Complete all automation forms successfully
    Given I navigate to the home page
    When I click the Automation link
    Then I should be on the automation page
    And I enter today's date in the date field
    And I select the C# radio button
    And I select Red from the colour options
    And I fill in the contact form with valid details
    And I select a course from the dropdown
    And I move the slider
    And I click the last submit button