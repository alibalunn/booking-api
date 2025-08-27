namespace BookingManagementSystem.Application.Interfaces.Services.TokenService
{
    public interface ITokenValidator
    {
        public Task ValidateAccessTokenAsync(string token);
        public Task ValidateRefreshTokenAsync(int userId, string token);
    }
}
