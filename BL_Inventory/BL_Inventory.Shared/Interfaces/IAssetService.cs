using BL_Inventory.Shared.DTOs.Assets;
using BL_Inventory.Shared.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Inventory.Shared.Interfaces
{
    public interface IAssetService
    {
        Task<ServiceResponse<List<AssetListDto>>> GetAllAssetsAsync(bool includeDeleted = false);
        Task<ServiceResponse<List<AssetListDto>>> GetMyAssignedAssetsAsync();
        Task<ServiceResponse<AssetFormDto>> GetAssetByIdAsync(int id);
        Task<ServiceResponse<AssetListDto>> CreateAssetAsync(AssetFormDto request);
        Task<ServiceResponse<AssetListDto>> UpdateAssetAsync(AssetFormDto request);
        Task<ServiceResponse<bool>> SoftDeleteAssetAsync(int id);
        Task<ServiceResponse<bool>> RestoreAssetAsync(int id);
        Task<ServiceResponse<bool>> AssignAssetAsync(AssignAssetRequestDto request);
        Task<ServiceResponse<bool>> ReturnAssetAsync(ReturnAssetRequestDto request);
        Task<ServiceResponse<List<AssignmentHistoryDto>>> GetAssignmentHistoriesAsync();
    }
}
