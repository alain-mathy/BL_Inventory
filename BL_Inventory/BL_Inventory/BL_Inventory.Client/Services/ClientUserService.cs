using BL_Inventory.Shared.DTOs.Auth;
using BL_Inventory.Shared.DTOs.Users;
using BL_Inventory.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Inventory.Client.Services
{
    public class ClientUserService(HttpClient httpClient) : IUserService
    {
        public async Task<ServiceResponse<List<UserListDto>>> GetAllUsersAsync()
        {
            var result = await httpClient.GetFromJsonAsync<ServiceResponse<List<UserListDto>>>("api/users");
            return result ?? ServiceResponse<List<UserListDto>>.Fail("Failed to load users.");
        }

        public async Task<ServiceResponse<UserProfileDto>> GetCurrentUserProfileAsync()
        {
            var result = await httpClient.GetFromJsonAsync<ServiceResponse<UserProfileDto>>("api/users/profile");
            return result ?? ServiceResponse<UserProfileDto>.Fail("Failed to load user profile.");
        }

        public async Task<ServiceResponse<UserProfileDto>> UpdateCurrentUserProfileAsync(UpdateProfileRequestDto request)
        {
            var response = await httpClient.PutAsJsonAsync("api/users/profile", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<UserProfileDto>>();
            return result ?? ServiceResponse<UserProfileDto>.Fail("Failed to update profile.");
        }

        public async Task<ServiceResponse<bool>> ChangePasswordAsync(ChangePasswordRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/users/change-password", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();
            return result ?? ServiceResponse<bool>.Fail("Failed to change password.");
        }

        public async Task<ServiceResponse<bool>> UpdateUserRoleAsync(UpdateUserRoleRequestDto request)
        {
            var response = await httpClient.PutAsJsonAsync("api/users/role", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();
            return result ?? ServiceResponse<bool>.Fail("Failed to update user role.");
        }

        public async Task<ServiceResponse<bool>> SoftDeleteUserAsync(int userId)
        {
            var response = await httpClient.DeleteAsync($"api/users/{userId}");
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();
            return result ?? ServiceResponse<bool>.Fail("Failed to delete user.");
        }

        public async Task<ServiceResponse<bool>> RestoreUserAsync(int userId)
        {
            var response = await httpClient.PutAsync($"api/users/{userId}/restore", null);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();
            return result ?? ServiceResponse<bool>.Fail("Failed to restore user.");
        }

    }
}
