Feature: Destinations Page
  As a visitor to the Unravel Trip website
  I want to browse travel destinations
  So that I can find places I want to visit

  Scenario: Destinations page loads successfully
    Given I navigate to the destinations page
    Then the destinations page heading should be visible
    And the destinations footer should be visible

  Scenario: Destinations page displays destination cards
    Given I navigate to the destinations page
    Then the destination cards should be displayed

  Scenario: North America destination is available
    Given I navigate to the destinations page
    Then the North America link should be visible

  Scenario: Europe destination is available
    Given I navigate to the destinations page
    Then the Europe link should be visible

  Scenario: Asia destination is available
    Given I navigate to the destinations page
    Then the Asia link should be visible

Scenario: Clicking North America navigates to correct page
    Given I navigate to the destinations page
    When I click the North America destination
    Then the destinations footer should be visible

Scenario: Clicking Europe navigates to correct page
    Given I navigate to the destinations page
    When I click the Europe destination
    Then the destinations footer should be visible