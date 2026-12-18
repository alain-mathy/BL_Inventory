using BL_Inventory.Data;
using BL_Inventory.Entities;
using BL_Inventory.Shared.DTOs.Auth;
using BL_Inventory.Shared.DTOs.Maintenance;
using BL_Inventory.Shared.Enums;
using BL_Inventory.Shared.Interfaces;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace BL_Inventory.Services
{
    public class ServerMaintenanceService(
    AppDbContext dbContext,
    IHttpContextAccessor httpContextAccessor) : IMaintenanceService
    {
        public async Task<ServiceResponse<List<MaintenanceTicketDto>>> GetAllTicketsAsync()
        {
            var tickets = await dbContext.MaintenanceTickets
                .AsNoTracking()
                .Include(t => t.Asset)
                .Include(t => t.ReportedByUser)
                .Where(t => !t.Asset.IsDeleted)
                .OrderBy(t => t.IsResolved)
                .ThenByDescending(t => t.ReportedAt)
                .Select(t => new MaintenanceTicketDto
                {
                    Id = t.Id,
                    IssueDescription = t.IssueDescription,
                    ResolutionNotes = t.ResolutionNotes,
                    RepairCost = t.RepairCost,
                    ReportedAt = t.ReportedAt,
                    ResolvedAt = t.ResolvedAt,
                    IsResolved = t.IsResolved,
                    AssetId = t.AssetId,
                    AssetTag = t.Asset.AssetTag,
                    AssetName = t.Asset.Name,
                    AssetStatus = t.Asset.Status,
                    ReportedByUserId = t.ReportedByUserId,
                    ReportedByUserName = $"{t.ReportedByUser.FirstName} {t.ReportedByUser.LastName}"
                })
                .ToListAsync();

            return ServiceResponse<List<MaintenanceTicketDto>>.Ok(tickets);
        }

        public async Task<ServiceResponse<List<MaintenanceTicketDto>>> GetMyTicketsAsync()
        {
            var userId = GetAuthenticatedUserId();
            if (userId is null)
            {
                return ServiceResponse<List<MaintenanceTicketDto>>.Fail("User is not authenticated.");
            }

            var tickets = await dbContext.MaintenanceTickets
                .AsNoTracking()
                .Include(t => t.Asset)
                .Include(t => t.ReportedByUser)
                .Where(t => !t.Asset.IsDeleted && (t.ReportedByUserId == userId.Value || t.Asset.AssignedToUserId == userId.Value))
                .OrderBy(t => t.IsResolved)
                .ThenByDescending(t => t.ReportedAt)
                .Select(t => new MaintenanceTicketDto
                {
                    Id = t.Id,
                    IssueDescription = t.IssueDescription,
                    ResolutionNotes = t.ResolutionNotes,
                    RepairCost = t.RepairCost,
                    ReportedAt = t.ReportedAt,
                    ResolvedAt = t.ResolvedAt,
                    IsResolved = t.IsResolved,
                    AssetId = t.AssetId,
                    AssetTag = t.Asset.AssetTag,
                    AssetName = t.Asset.Name,
                    AssetStatus = t.Asset.Status,
                    ReportedByUserId = t.ReportedByUserId,
                    ReportedByUserName = $"{t.ReportedByUser.FirstName} {t.ReportedByUser.LastName}"
                })
                .ToListAsync();

            return ServiceResponse<List<MaintenanceTicketDto>>.Ok(tickets);
        }

        public async Task<ServiceResponse<MaintenanceTicketDto>> CreateTicketAsync(CreateTicketRequestDto request)
        {
            var userId = GetAuthenticatedUserId();
            if (userId is null)
            {
                return ServiceResponse<MaintenanceTicketDto>.Fail("User is not authenticated.");
            }

            var asset = await dbContext.Assets
                .FirstOrDefaultAsync(a => a.Id == request.AssetId && !a.IsDeleted);

            if (asset is null)
            {
                return ServiceResponse<MaintenanceTicketDto>.Fail("Selected asset was not found.");
            }

            // Standard users can only report issues on assets assigned to them
            if (!IsManagerOrAdmin() && asset.AssignedToUserId != userId.Value)
            {
                return ServiceResponse<MaintenanceTicketDto>.Fail("You can only report maintenance issues on your own assigned assets.");
            }

            var ticket = new MaintenanceTicket
            {
                AssetId = asset.Id,
                ReportedByUserId = userId.Value,
                IssueDescription = request.IssueDescription.Trim(),
                ReportedAt = DateTime.UtcNow,
                IsResolved = false
            };

            dbContext.MaintenanceTickets.Add(ticket);

            if (request.SetAssetInMaintenance && asset.Status != AssetStatus.InMaintenance)
            {
                asset.Status = AssetStatus.InMaintenance;
                asset.UpdatedAt = DateTime.UtcNow;

                dbContext.AssignmentHistories.Add(new AssignmentHistory
                {
                    AssetId = asset.Id,
                    TargetUserId = asset.AssignedToUserId,
                    PerformedByUserId = userId.Value,
                    Action = AssignmentAction.SentToMaintenance,
                    ActionDate = DateTime.UtcNow,
                    Notes = $"Maintenance ticket opened: {ticket.IssueDescription}"
                });
            }

            await dbContext.SaveChangesAsync();

            var dto = new MaintenanceTicketDto
            {
                Id = ticket.Id,
                IssueDescription = ticket.IssueDescription,
                ReportedAt = ticket.ReportedAt,
                IsResolved = false,
                AssetId = asset.Id,
                AssetTag = asset.AssetTag,
                AssetName = asset.Name,
                AssetStatus = asset.Status,
                ReportedByUserId = userId.Value
            };

            return ServiceResponse<MaintenanceTicketDto>.Ok(dto, "Maintenance ticket submitted successfully.");
        }

        public async Task<ServiceResponse<bool>> ResolveTicketAsync(ResolveTicketRequestDto request)
        {
            var performedById = GetAuthenticatedUserId();
            if (performedById is null)
            {
                return ServiceResponse<bool>.Fail("User is not authenticated.");
            }

            var ticket = await dbContext.MaintenanceTickets
                .Include(t => t.Asset)
                .FirstOrDefaultAsync(t => t.Id == request.TicketId);

            if (ticket is null)
            {
                return ServiceResponse<bool>.Fail("Maintenance ticket not found.");
            }

            if (ticket.IsResolved)
            {
                return ServiceResponse<bool>.Fail("This ticket is already resolved.");
            }

            ticket.IsResolved = true;
            ticket.ResolvedAt = DateTime.UtcNow;
            ticket.ResolutionNotes = request.ResolutionNotes.Trim();
            ticket.RepairCost = request.RepairCost;

            if (request.RestoreAssetAvailability && ticket.Asset.Status == AssetStatus.InMaintenance)
            {
                // Check if any other unresolved tickets exist on the same asset
                var hasOtherOpenTickets = await dbContext.MaintenanceTickets
                    .AnyAsync(t => t.AssetId == ticket.AssetId && t.Id != ticket.Id && !t.IsResolved);

                if (!hasOtherOpenTickets)
                {
                    ticket.Asset.Status = ticket.Asset.AssignedToUserId.HasValue
                        ? AssetStatus.Assigned
                        : AssetStatus.Available;
                    ticket.Asset.UpdatedAt = DateTime.UtcNow;

                    dbContext.AssignmentHistories.Add(new AssignmentHistory
                    {
                        AssetId = ticket.AssetId,
                        TargetUserId = ticket.Asset.AssignedToUserId,
                        PerformedByUserId = performedById.Value,
                        Action = AssignmentAction.RestoredFromMaintenance,
                        ActionDate = DateTime.UtcNow,
                        Notes = $"Ticket #{ticket.Id} resolved: {ticket.ResolutionNotes}"
                    });
                }
            }

            await dbContext.SaveChangesAsync();

            return ServiceResponse<bool>.Ok(true, "Maintenance ticket resolved successfully.");
        }

        public async Task<ServiceResponse<DashboardStatsDto>> GetDashboardStatsAsync()
        {
            var activeAssets = await dbContext.Assets
                .AsNoTracking()
                .Where(a => !a.IsDeleted)
                .Select(a => new
                {
                    a.Status,
                    a.Category,
                    a.PurchasePrice,
                    a.WarrantyExpirationDate
                })
                .ToListAsync();

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var in60Days = today.AddDays(60);

            var stats = new DashboardStatsDto
            {
                TotalActiveAssets = activeAssets.Count,
                AvailableAssets = activeAssets.Count(a => a.Status == AssetStatus.Available),
                AssignedAssets = activeAssets.Count(a => a.Status == AssetStatus.Assigned),
                InMaintenanceAssets = activeAssets.Count(a => a.Status == AssetStatus.InMaintenance),
                LostOrStolenAssets = activeAssets.Count(a => a.Status == AssetStatus.LostOrStolen),
                TotalFleetValue = activeAssets.Sum(a => a.PurchasePrice),
                ExpiringWarrantiesCount = activeAssets.Count(a =>
                    a.WarrantyExpirationDate.HasValue &&
                    a.WarrantyExpirationDate.Value >= today &&
                    a.WarrantyExpirationDate.Value <= in60Days),
                TotalActiveUsers = await dbContext.Users.CountAsync(u => !u.IsDeleted),
                OpenTicketsCount = await dbContext.MaintenanceTickets.CountAsync(t => !t.IsResolved && !t.Asset.IsDeleted),
                TotalRepairCosts = await dbContext.MaintenanceTickets.SumAsync(t => t.RepairCost ?? 0m),
                AssetsByCategory = activeAssets
                    .GroupBy(a => a.Category.ToString())
                    .OrderByDescending(g => g.Count())
                    .ToDictionary(g => g.Key, g => g.Count())
            };

            return ServiceResponse<DashboardStatsDto>.Ok(stats);
        }

        private int? GetAuthenticatedUserId()
        {
            var claimValue = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claimValue, out var id) ? id : null;
        }

        private bool IsManagerOrAdmin()
        {
            var user = httpContextAccessor.HttpContext?.User;
            return user?.IsInRole(nameof(UserRole.Admin)) == true || user?.IsInRole(nameof(UserRole.Manager)) == true;
        }
    }
}
