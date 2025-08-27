using BookingManagementSystem.Application.Interfaces.Repositories;
using BookingManagementSystem.Application.Interfaces.Services.TokenService;
using BookingManagementSystem.Domain.Constants;
using BookingManagementSystem.Domain.Entities;
using BookingManagementSystem.Domain.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;


namespace BookingManagementSystem.Application.Services.TokenService
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly ITokenService _tokenService;
        private readonly ISystemUserRepository _systemUserRepository;
        private readonly RefreshTokenOptions _refreshTokenOptions;

        public RefreshTokenService(IRefreshTokenRepository refreshTokenRepository,
            ITokenService tokenService,
            ISystemUserRepository systemUserRepository,
            IConfiguration configuration,
            IOptions<RefreshTokenOptions> refreshTokenOptions)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _tokenService = tokenService;
            _systemUserRepository = systemUserRepository;
            _refreshTokenOptions = refreshTokenOptions.Value;
        }

        public async Task<RefreshToken> GetOrCreateRefreshTokenAsync(string userName)
        {
            var user = await GetUserAsync(userName);

            var existingRefreshToken = await _refreshTokenRepository.GetTokenByUserIdAsync(user.Id);

            if (existingRefreshToken != null)
                return existingRefreshToken;

            var refreshToken = GenerateRefreshToken(user);

            await _refreshTokenRepository.AddAsync(refreshToken);

            return refreshToken;
        }

        private async Task<SystemUser> GetUserAsync(string userName)
        {
            var trackedUser = await _systemUserRepository.GetByUserNameAsync(userName);

            if (trackedUser == null)
                throw new DomainValidationException("This user not found!", ErrorCodes.NotFound);

            return trackedUser;
        }

        private RefreshToken GenerateRefreshToken(SystemUser trackedUser)
        {
            return new RefreshToken
            {
                SystemUserId = trackedUser.Id,
                Token = _tokenService.GenerateRefreshToken(),
                MaxRetryCount = Convert.ToInt16(_refreshTokenOptions.MaxRetryCount),
                ExpireDate = DateTime.UtcNow.AddDays(_refreshTokenOptions.ExpirationDays)
            };
        }

        public async Task DeleteTokenByUserNameAsync(string refreshToken)
        {
            var executedTokencount = await _refreshTokenRepository.ExecuteByToken(refreshToken);
            if (executedTokencount == 0)
                throw new DomainValidationException("This token not found!", ErrorCodes.NotFound);
        }

    }
}
