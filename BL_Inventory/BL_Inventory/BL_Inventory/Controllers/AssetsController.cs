using BL_Inventory.Shared.DTOs.Assets;
using BL_Inventory.Shared.DTOs.Auth;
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
    public class AssetsController(IAssetService assetService) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<List<AssetListDto>>>> GetAllAssets([FromQuery] bool includeDeleted = false)
        {
            // Only Managers/Admins can request soft-deleted assets
            if (includeDeleted && !User.IsInRole(nameof(UserRole.Admin)) && !User.IsInRole(nameof(UserRole.Manager)))
            {
                includeDeleted = false;
            }

            var result = await assetService.GetAllAssetsAsync(includeDeleted);
            return Ok(result);
        }

        [HttpGet("my-assets")]
        public async Task<ActionResult<ServiceResponse<List<AssetListDto>>>> GetMyAssignedAssets()
        {
            var result = await assetService.GetMyAssignedAssetsAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        public async Task<ActionResult<ServiceResponse<AssetFormDto>>> GetAssetById(int id)
        {
            var result = await assetService.GetAssetByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        public async Task<ActionResult<ServiceResponse<AssetListDto>>> CreateAsset([FromBody] AssetFormDto request)
        {
            var result = await assetService.CreateAssetAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        public async Task<ActionResult<ServiceResponse<AssetListDto>>> UpdateAsset(int id, [FromBody] AssetFormDto request)
        {
            if (id != request.Id)
            {
                return BadRequest(ServiceResponse<AssetListDto>.Fail("Asset ID mismatch."));
            }

            var result = await assetService.UpdateAssetAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        public async Task<ActionResult<ServiceResponse<bool>>> SoftDeleteAsset(int id)
        {
            var result = await assetService.SoftDeleteAssetAsync(id);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPut("{id:int}/restore")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        public async Task<ActionResult<ServiceResponse<bool>>> RestoreAsset(int id)
        {
            var result = await assetService.RestoreAssetAsync(id);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("assign")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        public async Task<ActionResult<ServiceResponse<bool>>> AssignAsset([FromBody] AssignAssetRequestDto request)
        {
            var result = await assetService.AssignAssetAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("return")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        public async Task<ActionResult<ServiceResponse<bool>>> ReturnAsset([FromBody] ReturnAssetRequestDto request)
        {
            var result = await assetService.ReturnAssetAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("history")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        public async Task<ActionResult<ServiceResponse<List<AssignmentHistoryDto>>>> GetAssignmentHistories()
        {
            var result = await assetService.GetAssignmentHistoriesAsync();
            return Ok(result);
        }
    }
}
