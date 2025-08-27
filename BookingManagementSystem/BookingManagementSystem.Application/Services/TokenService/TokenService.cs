using BookingManagementSystem.Application.Interfaces.Services.TokenService;

namespace BookingManagementSystem.Application.Services.TokenService
{
    public class TokenService : ITokenService
    {
        private readonly IAccessTokenBuilder _accessTokenBuilder;
        private readonly IRefreshTokenGenerator _refreshTokenGenerator;
        public TokenService(IAccessTokenBuilder accessTokenBuilder, IRefreshTokenGenerator refreshTokenGenerator)
        {
            _accessTokenBuilder = accessTokenBuilder;
            _refreshTokenGenerator = refreshTokenGenerator;
        }

        public string GenerateAccessToken()
        {
            return _accessTokenBuilder.Build("denemetoken");
        }

        public string GenerateAccessTokenFromRefreshToken()
        {
            // check token existence from database -> repository
            // 
            throw new NotImplementedException();
        }

        public string GenerateRefreshToken()
        {
            return _refreshTokenGenerator.GenerateToken();
        }
    }
}
