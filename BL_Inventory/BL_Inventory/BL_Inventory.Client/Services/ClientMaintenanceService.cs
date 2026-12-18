using BL_Inventory.Shared.DTOs.Auth;
using BL_Inventory.Shared.DTOs.Maintenance;
using BL_Inventory.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Inventory.Client.Services
{
    public class ClientMaintenanceService(HttpClient httpClient) : IMaintenanceService
    {
        public async Task<ServiceResponse<List<MaintenanceTicketDto>>> GetAllTicketsAsync()
        {
            var result = await httpClient.GetFromJsonAsync<ServiceResponse<List<MaintenanceTicketDto>>>("api/maintenance");
            return result ?? ServiceResponse<List<MaintenanceTicketDto>>.Fail("Failed to load maintenance tickets.");
        }

        public async Task<ServiceResponse<List<MaintenanceTicketDto>>> GetMyTicketsAsync()
        {
            var result = await httpClient.GetFromJsonAsync<ServiceResponse<List<MaintenanceTicketDto>>>("api/maintenance/my-tickets");
            return result ?? ServiceResponse<List<MaintenanceTicketDto>>.Fail("Failed to load your tickets.");
        }

        public async Task<ServiceResponse<MaintenanceTicketDto>> CreateTicketAsync(CreateTicketRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/maintenance", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<MaintenanceTicketDto>>();
            return result ?? ServiceResponse<MaintenanceTicketDto>.Fail("Failed to create ticket.");
        }

        public async Task<ServiceResponse<bool>> ResolveTicketAsync(ResolveTicketRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/maintenance/resolve", request);
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>();
            return result ?? ServiceResponse<bool>.Fail("Failed to resolve ticket.");
        }

        public async Task<ServiceResponse<DashboardStatsDto>> GetDashboardStatsAsync()
        {
            var result = await httpClient.GetFromJsonAsync<ServiceResponse<DashboardStatsDto>>("api/maintenance/dashboard-stats");
            return result ?? ServiceResponse<DashboardStatsDto>.Fail("Failed to load dashboard statistics.");
        }
    }
}
