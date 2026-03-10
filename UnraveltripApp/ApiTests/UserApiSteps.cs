using NUnit.Framework;
using Reqnroll;
using RestSharp;
using Newtonsoft.Json;
using UnravelTripAutomationFramework.ApiClients;
using UnravelTripAutomationFramework.ApiModels;

namespace UnravelTripAutomationFramework.ApiTests
{
    [Binding]
    public class UserApiSteps
    {
        private readonly UserApiClient _apiClient;
        private RestResponse _response = null!;

        public UserApiSteps()
        {
            _apiClient = new UserApiClient();
        }

        // ── WHEN STEPS ──

        [When("I send a GET request to retrieve all users")]
        public async Task WhenISendAGetRequestToRetrieveAllUsers()
        {
            _response = await _apiClient.GetAllUsersAsync();
        }

        [When("I send a GET request for user with ID {int}")]
        public async Task WhenISendAGetRequestForUserWithId(int userId)
        {
            _response = await _apiClient.GetUserByIdAsync(userId);
        }

        [When("I send a GET request for a non-existent user")]
        public async Task WhenISendAGetRequestForANonExistentUser()
        {
            _response = await _apiClient.GetNonExistentUserAsync();
        }

        [When("I send a POST request to create a new user")]
        public async Task WhenISendAPostRequestToCreateANewUser()
        {
            var newUser = new CreateUserRequest
            {
                Name = "Sunil Test",
                Username = "suniltest",
                Email = "sunil.test@example.com"
            };
            _response = await _apiClient.CreateUserAsync(newUser);
        }

        [When("I send a PUT request to update user with ID {int}")]
        public async Task WhenISendAPutRequestToUpdateUserWithId(int userId)
        {
            var updatedUser = new UpdateUserRequest
            {
                Name = "Sunil Updated",
                Email = "sunil.updated@example.com"
            };
            _response = await _apiClient.UpdateUserAsync(userId, updatedUser);
        }

        [When("I send a DELETE request for user with ID {int}")]
        public async Task WhenISendADeleteRequestForUserWithId(int userId)
        {
            _response = await _apiClient.DeleteUserAsync(userId);
        }

        // ── THEN STEPS ──

        [Then("the response status code should be {int}")]
        public void ThenTheResponseStatusCodeShouldBe(int expectedStatusCode)
        {
            Assert.That((int)_response.StatusCode, Is.EqualTo(expectedStatusCode),
                $"Expected status code {expectedStatusCode} but got {(int)_response.StatusCode}");
        }

        [Then("the response should contain a list of users")]
        public void ThenTheResponseShouldContainAListOfUsers()
        {
            Assert.That(_response.Content, Is.Not.Null.And.Not.Empty,
                "Response content should not be empty");
            var users = JsonConvert.DeserializeObject<List<UserModel>>(_response.Content!);
            Assert.That(users, Is.Not.Null, "Response should deserialize to a list of users");
            Assert.That(users!.Count, Is.GreaterThan(0), "User list should not be empty");
        }

        [Then("the response should contain a user with ID {int}")]
        public void ThenTheResponseShouldContainAUserWithId(int expectedId)
        {
            Assert.That(_response.Content, Is.Not.Null.And.Not.Empty,
                "Response content should not be empty");
            var user = JsonConvert.DeserializeObject<UserModel>(_response.Content!);
            Assert.That(user, Is.Not.Null, "Response should deserialize to a user");
            Assert.That(user!.Id, Is.EqualTo(expectedId),
                $"Expected user ID {expectedId} but got {user.Id}");
        }

        [Then("the user email should not be empty")]
        public void ThenTheUserEmailShouldNotBeEmpty()
        {
            var user = JsonConvert.DeserializeObject<UserModel>(_response.Content!);
            Assert.That(user!.Email, Is.Not.Empty, "User email should not be empty");
        }

        [Then("the response should contain the created user details")]
        public void ThenTheResponseShouldContainTheCreatedUserDetails()
        {
            Assert.That(_response.Content, Is.Not.Null.And.Not.Empty,
                "Response content should not be empty");
            var createdUser = JsonConvert.DeserializeObject<CreateUserResponse>(_response.Content!);
            Assert.That(createdUser, Is.Not.Null, "Response should deserialize to a user");
            Assert.That(createdUser!.Name, Is.EqualTo("Sunil Test"),
                "Created user name should match");
            Assert.That(createdUser.Id, Is.GreaterThan(0), "Created user should have an ID");
        }

        [Then("the response should contain the updated user details")]
        public void ThenTheResponseShouldContainTheUpdatedUserDetails()
        {
            Assert.That(_response.Content, Is.Not.Null.And.Not.Empty,
                "Response content should not be empty");
            var updatedUser = JsonConvert.DeserializeObject<UpdateUserRequest>(_response.Content!);
            Assert.That(updatedUser, Is.Not.Null, "Response should deserialize to a user");
            Assert.That(updatedUser!.Name, Is.EqualTo("Sunil Updated"),
                "Updated user name should match");
        }
    }
}