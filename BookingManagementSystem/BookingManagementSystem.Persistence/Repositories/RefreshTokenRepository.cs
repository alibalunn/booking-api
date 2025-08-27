using BookingManagementSystem.Application.Interfaces.Repositories;
using BookingManagementSystem.Domain.Entities;
using BookingManagementSystem.Persistence.Contexts;
using BookingManagementSystem.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BookingManagementSystem.Infrastructure.Repositories
{
    public class RefreshTokenRepository : Repository<RefreshToken> , IRefreshTokenRepository
    {
        private readonly BookingDbContext _context;

        public RefreshTokenRepository(BookingDbContext context) : base(context)
        {
             _context = context;
        }

        public async Task<int> ExecuteByToken(string refreshToken)
        {
            return await Table
                .Where(t=>t.Token==refreshToken)
                .ExecuteDeleteAsync();
        }

        public async Task<RefreshToken?> GetByTokenAsync(string token)
            => await Table.FirstOrDefaultAsync(x => x.Token == token);

        public async Task<RefreshToken?> GetTokenByUserIdAsync(int userId)
            => await Table.FirstOrDefaultAsync(r=>r.SystemUserId == userId);
    }
}
