using BookingManagementSystem.Application.DTOs.Requests.SystemUserRequest;
using BookingManagementSystem.Application.Interfaces.Managers;
using BookingManagementSystem.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BookingManagementSystem.WebApi.Controllers
{
    [Route("")]
    public class HomeController : Controller
    {
        private readonly IAuthManager _authManager;
        private readonly ISystemUserManager _systemUserManager;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly ISystemUserRepository _systemUserRepository;
        public HomeController(IAuthManager authManager, 
            ISystemUserManager systemUserManager, 
            IRefreshTokenRepository refreshTokenRepository,
            ISystemUserRepository systemUserRepository)
        {
            _authManager = authManager;
            _systemUserManager = systemUserManager;
            _refreshTokenRepository = refreshTokenRepository;
            _systemUserRepository = systemUserRepository;
        }

        [HttpGet("test/generate_jwt_token")]
        public async Task<IActionResult> Index(SystemUserRequestDto user)
        {
            //await _systemUserManager.AddNewUserAsync(new Application.DTOs.Requests.SystemUserRequestDto
            //{
            //    Password = "al123",
            //    UserName = "ali"
            //});

            //await _systemUserManager.RemoveExistingUserAsync(3);

            return Ok(new
            {
                Token = await _authManager.LoginAsync(user)
            });
        }
        [HttpGet("test/get_refresh_token")]
        public async Task<IActionResult> Test(int userId)
        {
            var rft = await _refreshTokenRepository.GetTokenByUserIdAsync(userId);
            
            return Ok(new
            {
                RefreshToken = rft
            });
        }

        [HttpGet("test/system_user_filter")]
        public async Task<IActionResult> Test2(SystemUserFilterRequestDto filter)
        {
            var users = await _systemUserRepository.GetFilteredUsersAsync(filter);

            return Ok(new
            {
                FilteredUsers = users
            });
        }
    }
}
