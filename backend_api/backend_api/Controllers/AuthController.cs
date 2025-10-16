using Azure;
using backend_api.DTOs;
using backend_api.JWT;
using backend_api.Models;
using backend_api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace backend_api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] RegisterDTO model)
        {
            Console.WriteLine("auth register");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _authService.RegisterAsync(model, "Patient");

            if (response == null)
                return BadRequest(new
                {
                    Token = (string)null,
                    RefreshToken = (string)null,
                    FullName = "",
                    Email = "",
                    Message = "Registration failed. Check user details or password requirements."
                });

            return Created("", new
            {
                response.Token,
                response.RefreshToken,
                response.FullName,
                response.Email,
                response.Message
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO model)
        {
            //{  for demo
            //    "email": "deva@gmail.com.com",
            //     "password": "Devansh@123"
            //}
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _authService.LoginAsync(model);
            if (response == null)
                return Unauthorized(new
                {
                    Token = (string)null,
                    RefreshToken = (string)null,
                    FullName = "",
                    Email = "",
                    Message = "Invalid email or password."
                });

            return Ok(new
            {
                response.Token,
                response.RefreshToken,
                response.FullName,
                response.Email,
                response.Message
            });
        } 

        [HttpPost("refresh-token")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDTO request)
        {
            Console.WriteLine(request.RefreshToken);
            var response = await _authService.RefreshTokenAsync(request.RefreshToken);
            Console.WriteLine("response============================="+response);
            if (response == null)
                return Unauthorized(new { message = "Invalid or expired refresh token" });

            return Ok(new
            {
                response.Token,
                response.RefreshToken,
                response.FullName,
                response.Email,
                response.Message
            });
        }


        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] string refreshToken)
        {
            var success = await _authService.LogoutAsync(refreshToken);
            if (!success)
                return Unauthorized(new { message = "Invalid refresh token" });

            return Ok(new { message = "User logged out successfully" });
        }

    }
}
