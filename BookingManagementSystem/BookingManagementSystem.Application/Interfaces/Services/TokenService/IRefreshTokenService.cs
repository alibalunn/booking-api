using BookingManagementSystem.Domain.Entities;

namespace BookingManagementSystem.Application.Interfaces.Services.TokenService
{
    public interface IRefreshTokenService
    {
       Task<RefreshToken> GetOrCreateRefreshTokenAsync(string userName);
       Task DeleteTokenByUserNameAsync(string refreshToken);
    }
}
