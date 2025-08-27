using BookingManagementSystem.Application.Interfaces.Managers;
using BookingManagementSystem.Application.Interfaces.Policies;
using BookingManagementSystem.Application.Interfaces.Services.SystemUserService;
using BookingManagementSystem.Application.Interfaces.Services.TokenService;
using BookingManagementSystem.Application.Interfaces.Repositories;
using BookingManagementSystem.Application.DTOs.Requests.SystemUserRequest;
using BookingManagementSystem.Application.DTOs.Responses;
using BookingManagementSystem.Domain.Entities;

namespace BookingManagementSystem.Application.Managers
{
    public class AuthManager : IAuthManager
    {
        private readonly ITokenService _tokenService;
        private readonly ISystemUserService _systemUserService;
        private readonly IRefreshTokenService _refreshTokenService;

        public AuthManager(
            ITokenService tokenService,
            ISystemUserService systemUserService,
            ISystemUserPolicy systemUserPolicy,
            ITokenValidator tokenValidator,
            IRefreshTokenService refreshTokenService,
            ISystemUserRepository systemUserRepository)
        {
            _tokenService = tokenService;
            _systemUserService = systemUserService;
            _refreshTokenService = refreshTokenService;
        }

        public async Task<TokenResponseDTO> LoginAsync(SystemUserRequestDto systemUserRequest)
        {
            await _systemUserService.ValidateCredentialsAsync(systemUserRequest);

            var refreshToken = await _refreshTokenService.GetOrCreateRefreshTokenAsync(systemUserRequest.UserName);
            var accessToken = _tokenService.GenerateAccessToken();

            return new TokenResponseDTO
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
            };
        }

        public async Task LogoutAsync(string refreshToken)
        {
            await _refreshTokenService.DeleteTokenByUserNameAsync(refreshToken);
        }

        public string ReGenerateAccessToken(string refreshToken)
        {
            throw new NotImplementedException();
        }

        public Task RegisterAsync()
        {
            throw new NotImplementedException();
        }

        public Task ResetPasswordAsync()
        {
            throw new NotImplementedException();
        }
    }
}
