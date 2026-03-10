using RestSharp;
using Newtonsoft.Json;
using UnravelTripAutomationFramework.ApiModels;

namespace UnravelTripAutomationFramework.ApiClients
{
    public class UserApiClient
    {
        private readonly RestClient _client;
        private const string BaseUrl = "https://jsonplaceholder.typicode.com";

        public UserApiClient()
        {
            _client = new RestClient(BaseUrl);
        }

        // GET all users
        public async Task<RestResponse> GetAllUsersAsync()
        {
            var request = new RestRequest("/users", Method.Get);
            return await _client.ExecuteAsync(request);
        }

        // GET single user by ID
        public async Task<RestResponse> GetUserByIdAsync(int userId)
        {
            var request = new RestRequest($"/users/{userId}", Method.Get);
            return await _client.ExecuteAsync(request);
        }

        // GET user that does not exist
        public async Task<RestResponse> GetNonExistentUserAsync()
        {
            var request = new RestRequest("/users/9999", Method.Get);
            return await _client.ExecuteAsync(request);
        }

        // POST create a new user
        public async Task<RestResponse> CreateUserAsync(CreateUserRequest user)
        {
            var request = new RestRequest("/users", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(user);
            return await _client.ExecuteAsync(request);
        }

        // PUT update an existing user
        public async Task<RestResponse> UpdateUserAsync(int userId, UpdateUserRequest user)
        {
            var request = new RestRequest($"/users/{userId}", Method.Put);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(user);
            return await _client.ExecuteAsync(request);
        }

        // DELETE a user
        public async Task<RestResponse> DeleteUserAsync(int userId)
        {
            var request = new RestRequest($"/users/{userId}", Method.Delete);
            return await _client.ExecuteAsync(request);
        }
    }
}