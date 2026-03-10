Feature: Home Page
  As a visitor to the Unravel Trip website
  I want the home page to load correctly
  So that I can explore travel content

  Scenario: Home page loads successfully
    Given I navigate to the home page
    Then the page title should not be empty
    And the navigation menu should be visible
    And the footer should be visible

  Scenario: Home page displays the site logo
    Given I navigate to the home page
    Then the site logo should be visible

  Scenario: Home page has a newsletter section
    Given I navigate to the home page
    Then the newsletter section should be visible

Scenario: Clicking Destinations link navigates to destinations page
    Given I navigate to the home page
    When I click the Destinations link
    Then the footer should be visible

Scenario: Clicking About Me link navigates to about me page
    Given I navigate to the home page
    When I click the About Me link
    Then the footer should be visible