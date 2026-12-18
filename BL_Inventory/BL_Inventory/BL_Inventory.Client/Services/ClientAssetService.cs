using BL_Inventory.Shared.DTOs.Assets;
using BL_Inventory.Shared.DTOs.Auth;
using BL_Inventory.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Inventory.Client.Services
{
    public class ClientAssetService(HttpClient httpClient) : IAssetService
    {
        public async Task<ServiceResponse<List<AssetListDto>>> GetAllAssetsAsync(bool includeDeleted = false)
        {
            var result = await httpClient.GetFromJsonAsync<ServiceResponse<List<AssetListDto>>>(
                $"api/assets?includeDeleted={includeDeleted}");
            return result ?? ServiceResponse<List<AssetListDto>>.Fail("Failed to load assets.");
        }

        public async Task<ServiceResponse<List<AssetListDto>>> GetMyAssignedAssetsAsync()
        {
            var result = await httpClient.GetFromJsonAsync<ServiceResponse<List<AssetListDto>>>("api/assets/my-assets");
            return result ?? ServiceResponse<List<AssetListDto>>.Fail("Failed to load your assigned assets.");
        }

        public async Task<ServiceResponse<AssetFormDto>> GetAssetByIdAsync(int id)
        {
            var result = await httpClient.GetFromJsonAsync<ServiceResponse<AssetFormDto>>($"api/assets/{id}");
            return result ?? ServiceResponse<AssetFormDto>.Fail("Failed to load asset details.");
        }

        public async Task<ServiceResponse<AssetListDto>> CreateAssetAsync(AssetFormDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/assets", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<AssetListDto>>();
            return result ?? ServiceResponse<AssetListDto>.Fail("Failed to create asset.");
        }

        public async Task<ServiceResponse<AssetListDto>> UpdateAssetAsync(AssetFormDto request)
        {
            var response = await httpClient.PutAsJsonAsync($"api/assets/{request.Id}", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<AssetListDto>>();
            return result ?? ServiceResponse<AssetListDto>.Fail("Failed to update asset.");
        }

        public async Task<ServiceResponse<bool>> SoftDeleteAssetAsync(int id)
        {
            var response = await httpClient.DeleteAsync($"api/assets/{id}");
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();
            return result ?? ServiceResponse<bool>.Fail("Failed to archive asset.");
        }

        public async Task<ServiceResponse<bool>> RestoreAssetAsync(int id)
        {
            var response = await httpClient.PutAsync($"api/assets/{id}/restore", null);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();
            return result ?? ServiceResponse<bool>.Fail("Failed to restore asset.");
        }

        public async Task<ServiceResponse<bool>> AssignAssetAsync(AssignAssetRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/assets/assign", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();
            return result ?? ServiceResponse<bool>.Fail("Failed to assign asset.");
        }

        public async Task<ServiceResponse<bool>> ReturnAssetAsync(ReturnAssetRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/assets/return", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();
            return result ?? ServiceResponse<bool>.Fail("Failed to return asset.");
        }

        public async Task<ServiceResponse<List<AssignmentHistoryDto>>> GetAssignmentHistoriesAsync()
        {
            var result = await httpClient.GetFromJsonAsync<ServiceResponse<List<AssignmentHistoryDto>>>("api/assets/history");
            return result ?? ServiceResponse<List<AssignmentHistoryDto>>.Fail("Failed to load assignment history.");
        }
    }
}
