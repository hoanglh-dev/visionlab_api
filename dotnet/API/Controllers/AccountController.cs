
using BusinessObject.DTOs;
using BusinessObject.Services.AccountServices;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountServices _accountServices;
        public AccountController(IAccountServices accountServices)
        {
            _accountServices = accountServices;
        }
        [HttpPost("login")]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _accountServices.Login(request.Email, request.Password);
            return this.FromResult(result);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            var result = await _accountServices.Refresh(request.RefreshToken);
            return this.FromResult(result);
        }

        [Authorize]
        [HttpPost("logout-all")]
        public async Task<IActionResult> LogoutAll()
        {
            if (!Guid.TryParse(User.FindFirst("userid")?.Value, out var accountId))
                return Unauthorized();
            var result = await _accountServices.LogoutAll(accountId);
            return this.FromResult(result);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request)
        {
            var result = await _accountServices.Logout(request.RefreshToken);
            return this.FromResult(result);
        }
        [Authorize(Policy = "Admin")]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var result = await _accountServices.Register(request);
            return this.FromResult(result);
        }
    }
}