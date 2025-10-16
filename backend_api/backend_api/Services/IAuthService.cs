using backend_api.DTOs;

namespace backend_api.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDTO?> RegisterAsync(RegisterDTO model, string role = null);
        Task<AuthResponseDTO?> LoginAsync(LoginDTO model);
        Task<AuthResponseDTO?> RefreshTokenAsync(string refreshToken);
        Task<bool> LogoutAsync(string refreshToken);
    }
}
