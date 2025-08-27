using BookingManagementSystem.Application.Interfaces.Policies;
using BookingManagementSystem.Application.Services.TokenService;
using Microsoft.Extensions.Options;

namespace BookingManagementSystem.Infrastructure.Policies
{
    public class RefreshTokenPolicy : IRefreshTokenPolicy
    {
        private readonly RefreshTokenOptions _options;
        public RefreshTokenPolicy(IOptions<RefreshTokenOptions> options)
        {
            _options = options.Value;
        }

        public void Validate() // RefreshToken refreshToken
        {
            // if(refreshToken.ExpireDate < DateTime.UtcNow)
            // throw new UnauthorizedAccessException("Refresh token expired.");

            // if(token.MaxRetryAmount > _options.MaxRetryAmount)
            // throw new UnauthorizedAccessException("Maximum retry limit exceed.");
        }
    }
}
