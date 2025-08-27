namespace BookingManagementSystem.Application.Interfaces.Services.TokenService
{
    public interface IRefreshTokenGenerator
    {
        public string GenerateToken();
    }
}
