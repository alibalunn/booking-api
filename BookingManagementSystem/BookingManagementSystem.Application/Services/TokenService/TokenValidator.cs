using BookingManagementSystem.Application.Interfaces.Services.TokenService;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using BookingManagementSystem.Application.Interfaces.Policies;

namespace BookingManagementSystem.Application.Services.TokenService
{
    public class TokenValidator : ITokenValidator
    {
        private readonly TokenValidationParameters _parameters;
        private readonly IRefreshTokenPolicy _policy;
        public TokenValidator(
            TokenValidationParameters parameters,
            IRefreshTokenPolicy policy)
        {
            _parameters = parameters;
            _policy = policy;
        }

        public async Task ValidateAccessTokenAsync(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            try
            {
                await tokenHandler.ValidateTokenAsync(token, _parameters);
            }
            catch (SecurityTokenException ex)
            {
                throw new UnauthorizedAccessException("Invalid access token", ex);
            }
        }

        public async Task ValidateRefreshTokenAsync(int userId, string token)
        {
            // var token = tokenRepository.GetByUserId(token);
            // if(token == null || token.UserId != userId)
            // throw new UnauthorizedAccessException("Invalid Token");
            // _policy.Validate(refreshToken);
        }
    }
}
