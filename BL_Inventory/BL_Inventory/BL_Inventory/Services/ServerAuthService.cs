using BL_Inventory.Data;
using BL_Inventory.Entities;
using BL_Inventory.Security;
using BL_Inventory.Shared.DTOs.Auth;
using BL_Inventory.Shared.Enums;
using BL_Inventory.Shared.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BL_Inventory.Services
{
    public class ServerAuthService(
    AppDbContext dbContext,
    IPasswordHasher passwordHasher,
    IHttpContextAccessor httpContextAccessor) : IAuthService
    {
        public async Task<ServiceResponse<UserSessionDto>> LoginAsync(LoginRequestDto request)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var user = await dbContext.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail && !u.IsDeleted);

            if (user is null || !passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                return ServiceResponse<UserSessionDto>.Fail("Invalid email or password.");
            }

            user.LastLogin = DateTime.UtcNow;
            await dbContext.SaveChangesAsync();

            var sessionDto = new UserSessionDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role.Name
            };

            await SignInUserAsync(sessionDto);

            return ServiceResponse<UserSessionDto>.Ok(sessionDto, "Login successful.");
        }

        public async Task<ServiceResponse<UserSessionDto>> RegisterAsync(RegisterRequestDto request)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            // Check if an active or soft-deleted account already uses this email (due to unique index)
            var emailExists = await dbContext.Users
                .AnyAsync(u => u.Email.ToLower() == normalizedEmail);

            if (emailExists)
            {
                return ServiceResponse<UserSessionDto>.Fail("An account with this email already exists.");
            }

            var defaultRole = await dbContext.Roles
                .FirstOrDefaultAsync(r => r.Id == (int)UserRole.User);

            if (defaultRole is null)
            {
                return ServiceResponse<UserSessionDto>.Fail("Default user role is not configured in the database.");
            }

            var newUser = new User
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = normalizedEmail,
                PasswordHash = passwordHasher.HashPassword(request.Password),
                DateOfBirth = request.DateOfBirth,
                ImageUrl = NormalizeOptionalString(request.ImageUrl),
                Street = NormalizeOptionalString(request.Street),
                HouseNumber = NormalizeOptionalString(request.HouseNumber),
                PostalCode = NormalizeOptionalString(request.PostalCode),
                City = NormalizeOptionalString(request.City),
                RoleId = defaultRole.Id,
                CreatedAt = DateTime.UtcNow,
                LastLogin = DateTime.UtcNow,
                IsDeleted = false
            };

            dbContext.Users.Add(newUser);
            await dbContext.SaveChangesAsync();

            var sessionDto = new UserSessionDto
            {
                Id = newUser.Id,
                Email = newUser.Email,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                Role = defaultRole.Name
            };

            //await SignInUserAsync(sessionDto, isPersistent: true);

            return ServiceResponse<UserSessionDto>.Ok(sessionDto, "Registration successful.");
        }

        public async Task<ServiceResponse<bool>> LogoutAsync()
        {
            var httpContext = httpContextAccessor.HttpContext;
            if (httpContext is null)
            {
                return ServiceResponse<bool>.Fail("HTTP context is unavailable.");
            }

            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return ServiceResponse<bool>.Ok(true, "Logged out successfully.");
        }

        public async Task<ServiceResponse<UserSessionDto>> GetCurrentUserAsync()
        {
            var httpContext = httpContextAccessor.HttpContext;
            var principal = httpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(principal, out int userId))
            {
                return ServiceResponse<UserSessionDto>.Fail("User is not authenticated.");
            }

            var user = await dbContext.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);

            if (user is null)
            {
                await LogoutAsync();
                return ServiceResponse<UserSessionDto>.Fail("User account is no longer active.");
            }

            var sessionDto = new UserSessionDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role.Name
            };

            return ServiceResponse<UserSessionDto>.Ok(sessionDto);
        }


        private async Task SignInUserAsync(UserSessionDto user)
        {
            HttpContext? httpContext = httpContextAccessor.HttpContext;
            if (httpContext is null) return;
            string displayName = $"{user.FirstName} {user.LastName}";
            List<Claim> claims =
            [
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, displayName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.GivenName, user.FirstName),
                new(ClaimTypes.Surname, user.LastName),
                new(ClaimTypes.Role, user.Role)
            ];
            ClaimsIdentity identity = new(claims, CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);

            await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            });
        }

        private static string? NormalizeOptionalString(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
