using BL_Inventory.Shared.DTOs.Auth;
using BL_Inventory.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Inventory.Client.Services
{
    public class ClientAuthService(HttpClient httpClient) : IAuthService
    {
        public async Task<ServiceResponse<UserSessionDto>> LoginAsync(LoginRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/login", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<UserSessionDto>>();

            return result ?? ServiceResponse<UserSessionDto>.Fail("Unexpected error during login.");
        }

        public async Task<ServiceResponse<UserSessionDto>> RegisterAsync(RegisterRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/register", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<UserSessionDto>>();

            return result ?? ServiceResponse<UserSessionDto>.Fail("Unexpected error during registration.");
        }

        public async Task<ServiceResponse<bool>> LogoutAsync()
        {
            var response = await httpClient.PostAsync("api/auth/logout", null);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();

            return result ?? ServiceResponse<bool>.Fail("Unexpected error during logout.");
        }

        public async Task<ServiceResponse<UserSessionDto>> GetCurrentUserAsync()
        {
            var response = await httpClient.GetAsync("api/auth/me");

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return ServiceResponse<UserSessionDto>.Fail("Not authenticated.");
            }

            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<UserSessionDto>>();
            return result ?? ServiceResponse<UserSessionDto>.Fail("Unable to retrieve current user session.");
        }

    }
}
