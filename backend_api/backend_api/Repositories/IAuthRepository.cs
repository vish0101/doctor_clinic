using backend_api.Models;
using Microsoft.AspNetCore.Identity;

namespace backend_api.Repositories
{
    public interface IAuthRepository
    {
        Task<IdentityResult> RegisterUserAsync(ApplicationUser user, string password);
        Task<ApplicationUser> GetUserByEmailAsync(string email);
        Task<bool> CheckPasswordAsync(ApplicationUser user, string password);
        Task<bool> RoleExistsAsync(string roleName);
        Task<IdentityResult> CreateRoleAsync(string roleName);
        Task<IdentityResult> AddUserToRoleAsync(ApplicationUser user, string roleName);

        // ✅ New method to save refresh tokens or other changes
        Task<IdentityResult> UpdateUserAsync(ApplicationUser user);

        Task<List<ApplicationUser>> GetAllUsersWithRefreshTokens();

        Task<ApplicationUser?> GetUserByEmailOrPhoneAsync(string identifier);


    }
}
