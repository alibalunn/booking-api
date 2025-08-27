using BookingManagementSystem.Application.DTOs.Requests.SystemUserRequest;
using BookingManagementSystem.Application.Interfaces.Managers;
using Microsoft.AspNetCore.Mvc;

namespace BookingManagementSystem.WebApi.Controllers
{
    [Route("auth")]
    public class AuthController : Controller
    {
        private readonly IAuthManager _authManager;
        public AuthController(IAuthManager authManager)
        {
            _authManager = authManager;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(SystemUserRequestDto user)
        {
            return Ok(new
            {
                Token = await _authManager.LoginAsync(user),
            });
        }
    }
}
