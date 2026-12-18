using BL_Inventory.Shared.DTOs.Auth;
using BL_Inventory.Shared.DTOs.Users;
using BL_Inventory.Shared.Enums;
using BL_Inventory.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_Inventory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController(IUserService userService) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        public async Task<ActionResult<ServiceResponse<List<UserListDto>>>> GetAllUsers()
        {
            var result = await userService.GetAllUsersAsync();
            return Ok(result);
        }

        [HttpGet("profile")]
        public async Task<ActionResult<ServiceResponse<UserProfileDto>>> GetProfile()
        {
            var result = await userService.GetCurrentUserProfileAsync();
            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        [HttpPut("profile")]
        public async Task<ActionResult<ServiceResponse<UserProfileDto>>> UpdateProfile([FromBody] UpdateProfileRequestDto request)
        {
            var result = await userService.UpdateCurrentUserProfileAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("change-password")]
        public async Task<ActionResult<ServiceResponse<bool>>> ChangePassword([FromBody] ChangePasswordRequestDto request)
        {
            var result = await userService.ChangePasswordAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPut("role")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<ActionResult<ServiceResponse<bool>>> UpdateUserRole([FromBody] UpdateUserRoleRequestDto request)
        {
            var result = await userService.UpdateUserRoleAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        public async Task<ActionResult<ServiceResponse<bool>>> SoftDeleteUser(int id)
        {
            var result = await userService.SoftDeleteUserAsync(id);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPut("{id:int}/restore")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        public async Task<ActionResult<ServiceResponse<bool>>> RestoreUser(int id)
        {
            var result = await userService.RestoreUserAsync(id);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

    }
}
