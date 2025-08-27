namespace BookingManagementSystem.Application.Interfaces.Services.TokenService
{
    public interface ITokenService
    {
        public string GenerateAccessToken();
        public string GenerateRefreshToken();
        public string GenerateAccessTokenFromRefreshToken();
    }
}
