using BL_Inventory.Data;
using BL_Inventory.Entities;
using BL_Inventory.Shared.DTOs.Assets;
using BL_Inventory.Shared.DTOs.Auth;
using BL_Inventory.Shared.Enums;
using BL_Inventory.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BL_Inventory.Services
{
    public class ServerAssetService(
    AppDbContext dbContext,
    IHttpContextAccessor httpContextAccessor) : IAssetService
    {
        public async Task<ServiceResponse<List<AssetListDto>>> GetAllAssetsAsync(bool includeDeleted = false)
        {
            var query = dbContext.Assets
                .AsNoTracking()
                .Include(a => a.AssignedToUser)
                .AsQueryable();

            if (!includeDeleted)
            {
                query = query.Where(a => !a.IsDeleted);
            }

            var assets = await query
                .OrderBy(a => a.IsDeleted)
                .ThenByDescending(a => a.CreatedAt)
                .Select(a => new AssetListDto
                {
                    Id = a.Id,
                    AssetTag = a.AssetTag,
                    SerialNumber = a.SerialNumber,
                    Name = a.Name,
                    Brand = a.Brand,
                    Model = a.Model,
                    Specifications = a.Specifications,
                    Category = a.Category,
                    Status = a.Status,
                    PurchaseDate = a.PurchaseDate,
                    PurchasePrice = a.PurchasePrice,
                    WarrantyExpirationDate = a.WarrantyExpirationDate,
                    Notes = a.Notes,
                    IsDeleted = a.IsDeleted,
                    AssignedToUserId = a.AssignedToUserId,
                    AssignedToUserName = a.AssignedToUser != null
                        ? $"{a.AssignedToUser.FirstName} {a.AssignedToUser.LastName}"
                        : null,
                    AssignedToUserEmail = a.AssignedToUser != null ? a.AssignedToUser.Email : null,
                    OpenTicketsCount = a.MaintenanceTickets.Count(t => !t.IsResolved)
                })
                .ToListAsync();

            return ServiceResponse<List<AssetListDto>>.Ok(assets);
        }

        public async Task<ServiceResponse<List<AssetListDto>>> GetMyAssignedAssetsAsync()
        {
            var userId = GetAuthenticatedUserId();
            if (userId is null)
            {
                return ServiceResponse<List<AssetListDto>>.Fail("User is not authenticated.");
            }

            var assets = await dbContext.Assets
                .AsNoTracking()
                .Where(a => !a.IsDeleted && a.AssignedToUserId == userId.Value)
                .OrderBy(a => a.Name)
                .Select(a => new AssetListDto
                {
                    Id = a.Id,
                    AssetTag = a.AssetTag,
                    SerialNumber = a.SerialNumber,
                    Name = a.Name,
                    Brand = a.Brand,
                    Model = a.Model,
                    Specifications = a.Specifications,
                    Category = a.Category,
                    Status = a.Status,
                    PurchaseDate = a.PurchaseDate,
                    PurchasePrice = a.PurchasePrice,
                    WarrantyExpirationDate = a.WarrantyExpirationDate,
                    Notes = a.Notes,
                    AssignedToUserId = a.AssignedToUserId,
                    OpenTicketsCount = a.MaintenanceTickets.Count(t => !t.IsResolved)
                })
                .ToListAsync();

            return ServiceResponse<List<AssetListDto>>.Ok(assets);
        }

        public async Task<ServiceResponse<AssetFormDto>> GetAssetByIdAsync(int id)
        {
            var asset = await dbContext.Assets
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);

            if (asset is null)
            {
                return ServiceResponse<AssetFormDto>.Fail("Asset not found.");
            }

            var dto = new AssetFormDto
            {
                Id = asset.Id,
                AssetTag = asset.AssetTag,
                SerialNumber = asset.SerialNumber,
                Name = asset.Name,
                Brand = asset.Brand,
                Model = asset.Model,
                Specifications = asset.Specifications,
                Category = asset.Category,
                Status = asset.Status,
                PurchaseDate = asset.PurchaseDate,
                PurchasePrice = asset.PurchasePrice,
                WarrantyExpirationDate = asset.WarrantyExpirationDate,
                Notes = asset.Notes
            };

            return ServiceResponse<AssetFormDto>.Ok(dto);
        }

        public async Task<ServiceResponse<AssetListDto>> CreateAssetAsync(AssetFormDto request)
        {
            var normalizedTag = request.AssetTag.Trim().ToUpperInvariant();
            var normalizedSerial = request.SerialNumber.Trim().ToUpperInvariant();

            if (await dbContext.Assets.AnyAsync(a => a.AssetTag.ToUpper() == normalizedTag))
            {
                return ServiceResponse<AssetListDto>.Fail($"Asset tag '{normalizedTag}' is already in use.");
            }

            if (await dbContext.Assets.AnyAsync(a => a.SerialNumber.ToUpper() == normalizedSerial))
            {
                return ServiceResponse<AssetListDto>.Fail($"Serial number '{normalizedSerial}' is already registered.");
            }

            var asset = new Asset
            {
                AssetTag = normalizedTag,
                SerialNumber = normalizedSerial,
                Name = request.Name.Trim(),
                Brand = request.Brand.Trim(),
                Model = NormalizeOptionalString(request.Model),
                Specifications = NormalizeOptionalString(request.Specifications),
                Category = request.Category,
                Status = request.Status == AssetStatus.Assigned ? AssetStatus.Available : request.Status,
                PurchaseDate = request.PurchaseDate,
                PurchasePrice = request.PurchasePrice,
                WarrantyExpirationDate = request.WarrantyExpirationDate,
                Notes = NormalizeOptionalString(request.Notes),
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            dbContext.Assets.Add(asset);
            await dbContext.SaveChangesAsync();

            return ServiceResponse<AssetListDto>.Ok(MapToListDto(asset), "Asset created successfully.");
        }

        public async Task<ServiceResponse<AssetListDto>> UpdateAssetAsync(AssetFormDto request)
        {
            var asset = await dbContext.Assets
                .Include(a => a.AssignedToUser)
                .FirstOrDefaultAsync(a => a.Id == request.Id && !a.IsDeleted);

            if (asset is null)
            {
                return ServiceResponse<AssetListDto>.Fail("Asset not found.");
            }

            var normalizedTag = request.AssetTag.Trim().ToUpperInvariant();
            var normalizedSerial = request.SerialNumber.Trim().ToUpperInvariant();

            if (await dbContext.Assets.AnyAsync(a => a.Id != request.Id && a.AssetTag.ToUpper() == normalizedTag))
            {
                return ServiceResponse<AssetListDto>.Fail($"Asset tag '{normalizedTag}' is already in use by another asset.");
            }

            if (await dbContext.Assets.AnyAsync(a => a.Id != request.Id && a.SerialNumber.ToUpper() == normalizedSerial))
            {
                return ServiceResponse<AssetListDto>.Fail($"Serial number '{normalizedSerial}' is already in use by another asset.");
            }

            asset.AssetTag = normalizedTag;
            asset.SerialNumber = normalizedSerial;
            asset.Name = request.Name.Trim();
            asset.Brand = request.Brand.Trim();
            asset.Model = NormalizeOptionalString(request.Model);
            asset.Specifications = NormalizeOptionalString(request.Specifications);
            asset.Category = request.Category;
            asset.PurchaseDate = request.PurchaseDate;
            asset.PurchasePrice = request.PurchasePrice;
            asset.WarrantyExpirationDate = request.WarrantyExpirationDate;
            asset.Notes = NormalizeOptionalString(request.Notes);
            asset.UpdatedAt = DateTime.UtcNow;

            // Only update status directly if asset is not currently assigned to a user
            if (asset.AssignedToUserId is null && request.Status != AssetStatus.Assigned)
            {
                asset.Status = request.Status;
            }

            await dbContext.SaveChangesAsync();

            return ServiceResponse<AssetListDto>.Ok(MapToListDto(asset), "Asset updated successfully.");
        }

        public async Task<ServiceResponse<bool>> SoftDeleteAssetAsync(int id)
        {
            var performedById = GetAuthenticatedUserId();
            if (performedById is null)
            {
                return ServiceResponse<bool>.Fail("User is not authenticated.");
            }

            var asset = await dbContext.Assets
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);

            if (asset is null)
            {
                return ServiceResponse<bool>.Fail("Asset not found.");
            }

            if (asset.AssignedToUserId is not null)
            {
                return ServiceResponse<bool>.Fail("Cannot archive an assigned asset. Please return it first.");
            }

            asset.IsDeleted = true;
            asset.Status = AssetStatus.Retired;
            asset.UpdatedAt = DateTime.UtcNow;

            dbContext.AssignmentHistories.Add(new AssignmentHistory
            {
                AssetId = asset.Id,
                Action = AssignmentAction.Retired,
                ActionDate = DateTime.UtcNow,
                PerformedByUserId = performedById.Value,
                Notes = "Asset retired and archived."
            });

            await dbContext.SaveChangesAsync();

            return ServiceResponse<bool>.Ok(true, "Asset archived successfully.");
        }

        public async Task<ServiceResponse<bool>> RestoreAssetAsync(int id)
        {
            var asset = await dbContext.Assets
                .FirstOrDefaultAsync(a => a.Id == id && a.IsDeleted);

            if (asset is null)
            {
                return ServiceResponse<bool>.Fail("Archived asset not found.");
            }

            asset.IsDeleted = false;
            asset.Status = AssetStatus.Available;
            asset.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            return ServiceResponse<bool>.Ok(true, "Asset restored to available stock.");
        }

        public async Task<ServiceResponse<bool>> AssignAssetAsync(AssignAssetRequestDto request)
        {
            var performedById = GetAuthenticatedUserId();
            if (performedById is null)
            {
                return ServiceResponse<bool>.Fail("User is not authenticated.");
            }
            var asset = await dbContext.Assets
            .FirstOrDefaultAsync(a => a.Id == request.AssetId && !a.IsDeleted);
            if (asset is null)
            {
                return ServiceResponse<bool>.Fail("Asset not found.");
            }
            if (asset.Status != AssetStatus.Available || asset.AssignedToUserId is not null)
            {
                return ServiceResponse<bool>.Fail("Only available assets can be assigned.");
            }
            var targetUser = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == request.TargetUserId && !u.IsDeleted);
            if (targetUser is null)
            {
                return ServiceResponse<bool>.Fail("Target user does not exist or is deactivated.");
            }
            asset.AssignedToUserId = targetUser.Id;
            asset.Status = AssetStatus.Assigned;
            asset.UpdatedAt = DateTime.UtcNow;
            dbContext.AssignmentHistories.Add(new AssignmentHistory
            {
                AssetId = asset.Id,
                TargetUserId = targetUser.Id,
                PerformedByUserId = performedById.Value,
                Action = AssignmentAction.Assigned,
                ActionDate = DateTime.UtcNow,
                Notes = NormalizeOptionalString(request.Notes)
            });
            await dbContext.SaveChangesAsync();
            return ServiceResponse<bool>.Ok(true, $"Asset '{asset.AssetTag}' assigned to {targetUser.FirstName} {targetUser.LastName}.");
        }
        public async Task<ServiceResponse<bool>> ReturnAssetAsync(ReturnAssetRequestDto request)
        {
            var performedById = GetAuthenticatedUserId();
            if (performedById is null)
            {
                return ServiceResponse<bool>.Fail("User is not authenticated.");
            }
            var asset = await dbContext.Assets
            .FirstOrDefaultAsync(a => a.Id == request.AssetId && !a.IsDeleted);
            if (asset is null)
            {
                return ServiceResponse<bool>.Fail("Asset not found.");
            }
            if (asset.AssignedToUserId is null)
            {
                return ServiceResponse<bool>.Fail("This asset is not currently assigned to any user.");
            }
            var previousUserId = asset.AssignedToUserId;
            asset.AssignedToUserId = null;
            asset.Status = request.NewStatus == AssetStatus.Assigned ? AssetStatus.Available : request.NewStatus;
            asset.UpdatedAt = DateTime.UtcNow;
            dbContext.AssignmentHistories.Add(new AssignmentHistory
            {
                AssetId = asset.Id,
                TargetUserId = previousUserId,
                PerformedByUserId = performedById.Value,
                Action = request.NewStatus == AssetStatus.InMaintenance
            ? AssignmentAction.SentToMaintenance
            : AssignmentAction.Returned,
                ActionDate = DateTime.UtcNow,
                Notes = NormalizeOptionalString(request.Notes)
            });
            await dbContext.SaveChangesAsync();
            return ServiceResponse<bool>.Ok(true, $"Asset '{asset.AssetTag}' returned successfully.");
        }
        public async Task<ServiceResponse<List<AssignmentHistoryDto>>> GetAssignmentHistoriesAsync()
        {
            var histories = await dbContext.AssignmentHistories
            .AsNoTracking()
            .Include(h => h.Asset)
            .Include(h => h.TargetUser)
            .Include(h => h.PerformedByUser)
            .OrderByDescending(h => h.ActionDate)
            .Select(h => new AssignmentHistoryDto
            {
                Id = h.Id,
                Action = h.Action,
                ActionDate = h.ActionDate,
                Notes = h.Notes,
                AssetId = h.AssetId,
                AssetTag = h.Asset.AssetTag,
                AssetName = h.Asset.Name,
                TargetUserName = h.TargetUser != null
            ? $"{h.TargetUser.FirstName} {h.TargetUser.LastName}"
            : null,
                PerformedByUserName = $"{h.PerformedByUser.FirstName} {h.PerformedByUser.LastName}"
            })
            .ToListAsync();
            return ServiceResponse<List<AssignmentHistoryDto>>.Ok(histories);
        }
        private int? GetAuthenticatedUserId()
        {
            var claimValue = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claimValue, out var id) ? id : null;
        }
        private static string? NormalizeOptionalString(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        private static AssetListDto MapToListDto(Asset a) => new()
        {
            Id = a.Id,
            AssetTag = a.AssetTag,
            SerialNumber = a.SerialNumber,
            Name = a.Name,
            Brand = a.Brand,
            Model = a.Model,
            Specifications = a.Specifications,
            Category = a.Category,
            Status = a.Status,
            PurchaseDate = a.PurchaseDate,
            PurchasePrice = a.PurchasePrice,
            WarrantyExpirationDate = a.WarrantyExpirationDate,
            Notes = a.Notes,
            IsDeleted = a.IsDeleted,
            AssignedToUserId = a.AssignedToUserId,
            AssignedToUserName = a.AssignedToUser != null
        ? $"{a.AssignedToUser.FirstName} {a.AssignedToUser.LastName}"
        : null,
            AssignedToUserEmail = a.AssignedToUser?.Email
        };
    }
}
