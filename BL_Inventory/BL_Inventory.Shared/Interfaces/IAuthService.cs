

using BL_Inventory.Shared.DTOs.Auth;

namespace BL_Inventory.Shared.Interfaces
{
    public interface IAuthService
    {
        Task<ServiceResponse<UserSessionDto>> LoginAsync(LoginRequestDto request);
        Task<ServiceResponse<UserSessionDto>> RegisterAsync(RegisterRequestDto request);
        Task<ServiceResponse<bool>> LogoutAsync();
        Task<ServiceResponse<UserSessionDto>> GetCurrentUserAsync();
    }
}
