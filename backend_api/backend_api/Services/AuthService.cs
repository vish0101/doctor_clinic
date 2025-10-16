 using backend_api.DTOs;
using backend_api.JWT;
using backend_api.Models;
using backend_api.Repositories;
using Microsoft.Build.Framework;
using NuGet.Common;

namespace backend_api.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepo;
        private readonly IConfiguration _configuration;
        private readonly IPatientRepository _patientRepo;
        private readonly JwtToken _jwtToken;


        public AuthService(IAuthRepository authRepo, IConfiguration configuration, IPatientRepository patientRepo, JwtToken jwtToken)
        {
            _authRepo = authRepo;
            _configuration = configuration;
            _patientRepo = patientRepo;
            _jwtToken = jwtToken;
        }


        //UserName = doctorEmail,
        //            Email = doctorEmail,
        //            FirstName = "Mritunjay",
        //            LastName = "Pandit",
        //            DateOfBirth = new DateTime(1980, 5, 15),
        //            CountryCode = "+91",
        //            PhoneNumber = "9834563985",
        //            EmailConfirmed = true,
        //            PhoneNumberConfirmed = true,
        //            ProfilePictureUrl = "",
        //            IsBlocked = false,
        //            CreatedAt = DateTime.UtcNow

        public async Task<AuthResponseDTO?> RegisterAsync(RegisterDTO model, string role = "Patient")
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                DateOfBirth = model.DateOfBirth,
                CountryCode = model.CountryCode,
                PhoneNumber = model.PhoneNumber,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                IsBlocked = false,
                CreatedAt = DateTime.UtcNow
            };
            Console.WriteLine("line 1");
            // ✅ Handle profile picture
            if (model.ProfilePicture != null && model.ProfilePicture.Length > 0)
            {
                Console.WriteLine("Profile photo");
                var uploadsFolder = Path.Combine("wwwroot", "images", "profiles");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ProfilePicture.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ProfilePicture.CopyToAsync(stream);
                }

                user.ProfilePictureUrl = "/images/profiles/" + uniqueFileName;
            }

            Console.WriteLine("line 2");
            Console.WriteLine(user.ProfilePictureUrl+"---------"+user.ProfilePictureUrl.GetType());
            // 1. Register user
            var result = await _authRepo.RegisterUserAsync(user, model.Password);
            Console.WriteLine(result);
            if (!result.Succeeded) return null;

            
            Console.WriteLine("User created");

            // 2. Assign role
            if (!string.IsNullOrEmpty(role))
            {
                if (!await _authRepo.RoleExistsAsync(role))
                    await _authRepo.CreateRoleAsync(role);

                await _authRepo.AddUserToRoleAsync(user, role);
            }
            Console.WriteLine("line 3");

            // 3. Create related patient record
            var patient = new Patient
            {
                UserId = user.Id,
                Gender = model.Gender,
                IllnessHistory = model.IllnessHistory
            };

            await _patientRepo.AddAsync(patient); // You need to implement this in your repository
            Console.WriteLine("line 4");

            // 4. Generate JWT access token
            var token = await _jwtToken.GenerateJwtToken(user);

            // 5. Generate Refresh Token
            var refreshToken = _jwtToken.GenerateRefreshToken(user.Id);
            user.RefreshTokens ??= new List<RefreshToken>();
            user.RefreshTokens.Add(refreshToken);

            // 6. Save refresh token in DB
            await _authRepo.UpdateUserAsync(user);

            // 7. Return both tokens
            return new AuthResponseDTO
            {
                Token = token,
                RefreshToken = refreshToken.Token,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                Message = "User registered successfully"
            };
        }

        public async Task<AuthResponseDTO?> LoginAsync(LoginDTO model)
        {
            var isUser = await _authRepo.GetUserByEmailOrPhoneAsync(model.Identifier);
            if (isUser == null) return new AuthResponseDTO
            {
                Token = null,
                RefreshToken = null,
                FullName = null,
                Email = null,
                Message = "User NOT FOUND"
            };

            // 🔒 Blocked check
            if (isUser.IsBlocked.Equals(true)) // Or isUser.IsBlocked == true
            {
                // You could also throw a custom exception here
                return new AuthResponseDTO
                {
                    Token = null,
                    RefreshToken = null,
                    FullName = $"{isUser.FirstName} {isUser.LastName}",
                    Email = isUser.Email,
                    Message = "User is blocked. Contact support."
                };
            }
            var isCorrect = _authRepo.CheckPasswordAsync(isUser, model.Password).Result;
            if (!isCorrect) return new AuthResponseDTO
            {
                Token = null,
                RefreshToken = null,
                FullName = null,
                Email = null,
                Message = "Password is inCorrect"
            }; 

            // 1. Generate JWT access token
            var token = await _jwtToken.GenerateJwtToken(isUser);

            // 2. Generate Refresh Token
            var refreshToken = _jwtToken.GenerateRefreshToken(isUser.Id);
            isUser.RefreshTokens ??= new List<RefreshToken>();
            isUser.RefreshTokens.Add(refreshToken);

            // 3. Save Refresh Token to DB;
            await _authRepo.UpdateUserAsync(isUser); // make sure your repo has an UpdateUserAsync

            // 4. Return both tokens
            return new AuthResponseDTO
            {
                Token = token,
                RefreshToken = refreshToken.Token,
                FullName = $"{isUser.FirstName} {isUser.LastName}",
                Email = isUser.Email,
                Message = "User Logged in successfully"
            };

        }


        public async Task<AuthResponseDTO?> RefreshTokenAsync(string refreshToken)
        {
            // Find user with this refresh token
            var users = await _authRepo.GetAllUsersWithRefreshTokens(); // we’ll add this in repo
            var user = users.SingleOrDefault(u => u.RefreshTokens.Any(t => t.Token == refreshToken));

            if (user == null) return null;

            var storedToken = user.RefreshTokens.Single(x => x.Token == refreshToken);
            if (!storedToken.IsActive) return null;

            // Revoke old token
            storedToken.Revoked = DateTime.UtcNow;

            // Generate new tokens
            var newJwt = await _jwtToken.GenerateJwtToken(user);
            var newRefreshToken = _jwtToken.GenerateRefreshToken(user.Id);
            user.RefreshTokens.Add(newRefreshToken);

            await _authRepo.UpdateUserAsync(user);

            return new AuthResponseDTO
            {
                Token = newJwt,
                RefreshToken = newRefreshToken.Token,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                Message = "Token refreshed successfully"
            };
        }


        public async Task<bool> LogoutAsync(string refreshToken)
        {
            var users = await _authRepo.GetAllUsersWithRefreshTokens();
            var user = users.SingleOrDefault(u => u.RefreshTokens.Any(t => t.Token == refreshToken));

            if (user == null) return false;

            var storedToken = user.RefreshTokens.Single(x => x.Token == refreshToken);
            if (!storedToken.IsActive) return false;

            storedToken.Revoked = DateTime.UtcNow;
            await _authRepo.UpdateUserAsync(user);

            return true;
        }
    }
}
