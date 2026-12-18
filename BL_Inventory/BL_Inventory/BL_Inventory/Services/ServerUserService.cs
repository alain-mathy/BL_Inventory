using BL_Inventory.Data;
using BL_Inventory.Security;
using BL_Inventory.Shared.DTOs.Auth;
using BL_Inventory.Shared.DTOs.Users;
using BL_Inventory.Shared.Enums;
using BL_Inventory.Shared.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BL_Inventory.Services
{
    public class ServerUserService(
            AppDbContext dbContext,
            IPasswordHasher passwordHasher,
            IHttpContextAccessor httpContextAccessor) : IUserService
    {
        public async Task<ServiceResponse<List<UserListDto>>> GetAllUsersAsync()
        {
            var users = await dbContext.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .OrderBy(u => u.IsDeleted)
                .ThenBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .Select(u => new UserListDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    ImageUrl = u.ImageUrl,
                    RoleId = u.RoleId,
                    RoleName = u.Role.Name,
                    CreatedAt = u.CreatedAt,
                    LastLogin = u.LastLogin,
                    IsDeleted = u.IsDeleted,
                    AssignedAssetsCount = u.AssignedAssets.Count(a => !a.IsDeleted)
                })
                .ToListAsync();

            return ServiceResponse<List<UserListDto>>.Ok(users);
        }

        public async Task<ServiceResponse<UserProfileDto>> GetCurrentUserProfileAsync()
        {
            var userId = GetAuthenticatedUserId();
            if (userId is null)
            {
                return ServiceResponse<UserProfileDto>.Fail("User is not authenticated.");
            }

            var user = await dbContext.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId.Value && !u.IsDeleted);

            if (user is null)
            {
                return ServiceResponse<UserProfileDto>.Fail("User profile not found.");
            }

            var dto = new UserProfileDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                ImageUrl = user.ImageUrl,
                DateOfBirth = user.DateOfBirth,
                Street = user.Street,
                HouseNumber = user.HouseNumber,
                PostalCode = user.PostalCode,
                City = user.City,
                RoleName = user.Role.Name,
                CreatedAt = user.CreatedAt,
                LastLogin = user.LastLogin
            };

            return ServiceResponse<UserProfileDto>.Ok(dto);
        }

        public async Task<ServiceResponse<UserProfileDto>> UpdateCurrentUserProfileAsync(UpdateProfileRequestDto request)
        {
            var userId = GetAuthenticatedUserId();
            if (userId is null)
            {
                return ServiceResponse<UserProfileDto>.Fail("User is not authenticated.");
            }

            var user = await dbContext.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId.Value && !u.IsDeleted);

            if (user is null)
            {
                return ServiceResponse<UserProfileDto>.Fail("User not found.");
            }

            user.FirstName = request.FirstName.Trim();
            user.LastName = request.LastName.Trim();
            user.DateOfBirth = request.DateOfBirth;
            user.ImageUrl = NormalizeOptionalString(request.ImageUrl);
            user.Street = NormalizeOptionalString(request.Street);
            user.HouseNumber = NormalizeOptionalString(request.HouseNumber);
            user.PostalCode = NormalizeOptionalString(request.PostalCode);
            user.City = NormalizeOptionalString(request.City);
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            // Refresh the authentication cookie so MainLayout / AuthDisplay reflects the new name immediately
            await RefreshUserCookieAsync(user.Id, user.Email, user.FirstName, user.LastName, user.Role.Name);

            var updatedDto = new UserProfileDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                ImageUrl = user.ImageUrl,
                DateOfBirth = user.DateOfBirth,
                Street = user.Street,
                HouseNumber = user.HouseNumber,
                PostalCode = user.PostalCode,
                City = user.City,
                RoleName = user.Role.Name,
                CreatedAt = user.CreatedAt,
                LastLogin = user.LastLogin
            };

            return ServiceResponse<UserProfileDto>.Ok(updatedDto, "Profile updated successfully.");
        }

        public async Task<ServiceResponse<bool>> ChangePasswordAsync(ChangePasswordRequestDto request)
        {
            var userId = GetAuthenticatedUserId();
            if (userId is null)
            {
                return ServiceResponse<bool>.Fail("User is not authenticated.");
            }

            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == userId.Value && !u.IsDeleted);

            if (user is null)
            {
                return ServiceResponse<bool>.Fail("User not found.");
            }

            if (!passwordHasher.VerifyPassword(request.CurrentPassword, user.PasswordHash))
            {
                return ServiceResponse<bool>.Fail("The current password is incorrect.");
            }

            user.PasswordHash = passwordHasher.HashPassword(request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            return ServiceResponse<bool>.Ok(true, "Password changed successfully.");
        }

        public async Task<ServiceResponse<bool>> UpdateUserRoleAsync(UpdateUserRoleRequestDto request)
        {
            var currentAdminId = GetAuthenticatedUserId();
            if (currentAdminId == request.UserId)
            {
                return ServiceResponse<bool>.Fail("You cannot change your own role.");
            }

            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == request.UserId && !u.IsDeleted);

            if (user is null)
            {
                return ServiceResponse<bool>.Fail("Target user not found.");
            }

            var roleExists = await dbContext.Roles
                .AnyAsync(r => r.Id == (int)request.NewRole);

            if (!roleExists)
            {
                return ServiceResponse<bool>.Fail("Selected role does not exist.");
            }

            user.RoleId = (int)request.NewRole;
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            return ServiceResponse<bool>.Ok(true, $"User role updated to {request.NewRole}.");
        }

        public async Task<ServiceResponse<bool>> SoftDeleteUserAsync(int userId)
        {
            var currentUserId = GetAuthenticatedUserId();
            if (currentUserId == userId)
            {
                return ServiceResponse<bool>.Fail("You cannot delete your own account.");
            }

            var user = await dbContext.Users
                .Include(u => u.AssignedAssets)
                .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);

            if (user is null)
            {
                return ServiceResponse<bool>.Fail("User not found.");
            }

            // Security check: Only an Admin can deactivate another Admin or Manager
            if (!IsCurrentUserAdmin() && user.RoleId != (int)UserRole.User)
            {
                return ServiceResponse<bool>.Fail("Managers can only deactivate standard User accounts.");
            }

            // Prevent deleting a user who still holds company IT assets
            if (user.AssignedAssets.Any(a => !a.IsDeleted))
            {
                return ServiceResponse<bool>.Fail("Cannot delete this user because they still have assigned IT assets. Please unassign their assets first.");
            }

            user.IsDeleted = true;
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            return ServiceResponse<bool>.Ok(true, "User account deactivated successfully.");
        }

        public async Task<ServiceResponse<bool>> RestoreUserAsync(int userId)
        {
            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == userId && u.IsDeleted);

            if (user is null)
            {
                return ServiceResponse<bool>.Fail("Deactivated user not found.");
            }

            // Security check: Only an Admin can restore an Admin or Manager account
            if (!IsCurrentUserAdmin() && user.RoleId != (int)UserRole.User)
            {
                return ServiceResponse<bool>.Fail("Managers can only restore standard User accounts.");
            }

            user.IsDeleted = false;
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            return ServiceResponse<bool>.Ok(true, "User account restored successfully.");
        }

        private bool IsCurrentUserAdmin()
        {
            return httpContextAccessor.HttpContext?.User.IsInRole(nameof(UserRole.Admin)) == true;
        }


        private int? GetAuthenticatedUserId()
        {
            var claimValue = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claimValue, out var id) ? id : null;
        }

        private static string? NormalizeOptionalString(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private async Task RefreshUserCookieAsync(int userId, string email, string firstName, string lastName, string roleName)
        {
            var httpContext = httpContextAccessor.HttpContext;
            if (httpContext is null) return;

            var displayName = $"{firstName} {lastName}";
            List<Claim> claims =
            [
                new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Name, displayName),
            new(ClaimTypes.Email, email),
            new(ClaimTypes.GivenName, firstName),
            new(ClaimTypes.Surname, lastName),
            new(ClaimTypes.Role, roleName)
            ];

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);

            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                });
        }

    }
}
