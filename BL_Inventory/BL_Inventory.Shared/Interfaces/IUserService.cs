using BL_Inventory.Shared.DTOs.Auth;
using BL_Inventory.Shared.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Inventory.Shared.Interfaces
{
    public interface IUserService
    {
        Task<ServiceResponse<List<UserListDto>>> GetAllUsersAsync();
        Task<ServiceResponse<UserProfileDto>> GetCurrentUserProfileAsync();
        Task<ServiceResponse<UserProfileDto>> UpdateCurrentUserProfileAsync(UpdateProfileRequestDto request);
        Task<ServiceResponse<bool>> ChangePasswordAsync(ChangePasswordRequestDto request);
        Task<ServiceResponse<bool>> UpdateUserRoleAsync(UpdateUserRoleRequestDto request);
        Task<ServiceResponse<bool>> SoftDeleteUserAsync(int userId);
        Task<ServiceResponse<bool>> RestoreUserAsync(int userId);
    }
}
