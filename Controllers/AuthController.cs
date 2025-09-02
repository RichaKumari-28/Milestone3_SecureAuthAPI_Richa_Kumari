using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecureAuthAPI.Models;
using SecureAuthAPI.Services;

namespace SecureAuthAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly TokenService _tokenService;

        public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, TokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager.FindByNameAsync(dto.Username);
            if (user == null) return Unauthorized("Invalid credentials");

            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
            if (!result.Succeeded) return Unauthorized("Invalid credentials");

            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenService.GenerateToken(user, roles);

            return Ok(new { token, expires_in = 3600, user = new { id = user.Id, username = user.UserName, roles } });
        }

        [HttpPost("oauth")]
        public IActionResult OAuth(OAuthDto dto)
        {
            // Simulated OAuth validation
            if (dto.Provider == "google" && !string.IsNullOrEmpty(dto.Token))
            {
                var user = new ApplicationUser { UserName = "google_user", Email = "google@example.com" };
                var roles = new List<string> { "User" };
                var token = _tokenService.GenerateToken(user, roles);

                return Ok(new { token, expires_in = 3600, user = new { id = 2, username = user.UserName, roles } });
            }

            return Unauthorized("Invalid OAuth token");
        }
    }
}