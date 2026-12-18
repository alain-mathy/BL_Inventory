using BL_Inventory.Shared.DTOs.Auth;
using BL_Inventory.Shared.DTOs.Maintenance;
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
    public class MaintenanceController(IMaintenanceService maintenanceService) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        public async Task<ActionResult<ServiceResponse<List<MaintenanceTicketDto>>>> GetAllTickets()
        {
            var result = await maintenanceService.GetAllTicketsAsync();
            return Ok(result);
        }

        [HttpGet("my-tickets")]
        public async Task<ActionResult<ServiceResponse<List<MaintenanceTicketDto>>>> GetMyTickets()
        {
            var result = await maintenanceService.GetMyTicketsAsync();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ServiceResponse<MaintenanceTicketDto>>> CreateTicket([FromBody] CreateTicketRequestDto request)
        {
            var result = await maintenanceService.CreateTicketAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("resolve")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        public async Task<ActionResult<ServiceResponse<bool>>> ResolveTicket([FromBody] ResolveTicketRequestDto request)
        {
            var result = await maintenanceService.ResolveTicketAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("dashboard-stats")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<DashboardStatsDto>>> GetDashboardStats()
        {
            var result = await maintenanceService.GetDashboardStatsAsync();
            return Ok(result);
        }
    }
}
