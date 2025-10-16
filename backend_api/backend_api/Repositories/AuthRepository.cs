using backend_api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend_api.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AuthRepository(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IdentityResult> RegisterUserAsync(ApplicationUser user, string password)
        {
            Console.WriteLine("in auth repo");
            return await _userManager.CreateAsync(user, password);
        }

        public async Task<ApplicationUser> GetUserByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        public async Task<bool> CheckPasswordAsync(ApplicationUser user, string password)
        {
            return await _userManager.CheckPasswordAsync(user, password);
        }

        public async Task<bool> RoleExistsAsync(string roleName)
        {
            return await _roleManager.RoleExistsAsync(roleName);
        }

        public async Task<IdentityResult> CreateRoleAsync(string roleName)
        {
            return await _roleManager.CreateAsync(new IdentityRole(roleName));
        }

        public async Task<IdentityResult> AddUserToRoleAsync(ApplicationUser user, string roleName)
        {
            return await _userManager.AddToRoleAsync(user, roleName);
        }

        public async Task<IdentityResult> UpdateUserAsync(ApplicationUser user)
        {
            return await _userManager.UpdateAsync(user);
        }

        public async Task<List<ApplicationUser>> GetAllUsersWithRefreshTokens()
        {
            return await _userManager.Users
                .Include(u => u.RefreshTokens)
                .ToListAsync();
        }

        public async Task<ApplicationUser?> GetUserByEmailOrPhoneAsync(string identifier)
        {
            // First try to find by email
            var user = await _userManager.FindByEmailAsync(identifier);
            if (user != null) return user;

            // Then try to find by phone number
            // Note: UserManager does not have FindByPhoneNumberAsync by default
            // So we query Users directly
            user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == identifier);

            return user;
        }

    }
}
