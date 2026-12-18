using BL_Inventory.Shared.DTOs.Auth;
using BL_Inventory.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_Inventory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<UserSessionDto>>> Login([FromBody] LoginRequestDto request)
        {
            var result = await authService.LoginAsync(request);
            if (!result.Success)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<UserSessionDto>>> Register([FromBody] RegisterRequestDto request)
        {
            var result = await authService.RegisterAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<ActionResult<ServiceResponse<bool>>> Logout()
        {
            var result = await authService.LogoutAsync();
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<ServiceResponse<UserSessionDto>>> GetCurrentUser()
        {
            var result = await authService.GetCurrentUserAsync();
            if (!result.Success)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }

    }
}
