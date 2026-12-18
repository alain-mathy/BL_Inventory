using BL_Inventory.Shared.DTOs.Auth;
using BL_Inventory.Shared.DTOs.Maintenance;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Inventory.Shared.Interfaces
{
    public interface IMaintenanceService
    {
        Task<ServiceResponse<List<MaintenanceTicketDto>>> GetAllTicketsAsync();
        Task<ServiceResponse<List<MaintenanceTicketDto>>> GetMyTicketsAsync();
        Task<ServiceResponse<MaintenanceTicketDto>> CreateTicketAsync(CreateTicketRequestDto request);
        Task<ServiceResponse<bool>> ResolveTicketAsync(ResolveTicketRequestDto request);
        Task<ServiceResponse<DashboardStatsDto>> GetDashboardStatsAsync();
    }
}
