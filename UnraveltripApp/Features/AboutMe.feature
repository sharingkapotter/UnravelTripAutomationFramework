Feature: About Me Page
  As a visitor to the Unravel Trip website
  I want to learn about the author
  So that I can connect with them and follow their journey

  Scenario: About Me page loads successfully
    Given I navigate to the about me page
    Then the about me page heading should be visible
    And the about me footer should be visible

  Scenario: About Me page displays profile image
    Given I navigate to the about me page
    Then the profile image should be visible

  Scenario: About Me page displays author description
    Given I navigate to the about me page
    Then the about me text should be visible

  Scenario: About Me page has Instagram link
    Given I navigate to the about me page
    Then the Instagram link should be visible

  Scenario: About Me page has TikTok link
    Given I navigate to the about me page
    Then the TikTok link should be visible

  Scenario: About Me page has Twitter link
    Given I navigate to the about me page
    Then the Twitter link should be visible

  Scenario: About Me page has YouTube link
    Given I navigate to the about me page
    Then the YouTube link should be visible