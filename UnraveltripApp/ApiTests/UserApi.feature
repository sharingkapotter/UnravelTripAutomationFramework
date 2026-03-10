
Feature: User API
  As a developer
  I want to test the JSONPlaceholder User API
  So that I can verify all endpoints work correctly

  @api
  Scenario: Get all users returns a successful response
    When I send a GET request to retrieve all users
    Then the response status code should be 200
    And the response should contain a list of users

   @api
  Scenario: Get a single user by ID returns correct user
    When I send a GET request for user with ID 1
    Then the response status code should be 200
    And the response should contain a user with ID 1
    And the user email should not be empty

  @api
  Scenario: Get a non-existent user returns 404
    When I send a GET request for a non-existent user
    Then the response status code should be 404

  @api
  Scenario: Create a new user returns 201
    When I send a POST request to create a new user
    Then the response status code should be 201
    And the response should contain the created user details

  @api
  Scenario: Update an existing user returns 200
    When I send a PUT request to update user with ID 1
    Then the response status code should be 200
    And the response should contain the updated user details

  @api
  Scenario: Delete a user returns 200
    When I send a DELETE request for user with ID 1
    Then the response status code should be 200