using BookingManagementSystem.Domain.Entities;

namespace BookingManagementSystem.Application.Interfaces.Repositories
{
    public interface IRefreshTokenRepository:IRepository<RefreshToken>
    {
        Task<RefreshToken?> GetByTokenAsync(string token);
        Task<RefreshToken?> GetTokenByUserIdAsync(int userId);
        Task<int> ExecuteByToken(string refreshToken);
    }
}
