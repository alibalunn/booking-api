using BookingManagementSystem.Application.Interfaces.Repositories;
using BookingManagementSystem.Domain.Entities;
using BookingManagementSystem.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace BookingManagementSystem.Persistence.Repositories
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        public readonly DbSet<T> Table;
        private readonly BookingDbContext _context;
        public Repository(BookingDbContext context)
        {
            Table = context.Set<T>();
            _context = context;
        }

        public async Task AddAsync(T entity)
        {
            await Table.AddAsync(entity);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            T target = await Table.FirstAsync(t => t.Id == entity.Id);
            
            Table.Remove(target);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteById(int id)
        {
            T target = await Table.FirstAsync(t => t.Id == id);

            Table.Remove(target);
            await _context.SaveChangesAsync();
        }

        public async Task<int> ExecuteDeleteAsync(int id)
        {
            return await Table
                .Where(t => t.Id == id)
                .ExecuteDeleteAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
            => await Table.ToListAsync();

        public async Task<T?> GetByIdAsync(int id)
            => await Table.FirstOrDefaultAsync(t => t.Id == id);

        public async Task UpdateAsync(T entity)
        {
            Table.Update(entity);

            await _context.SaveChangesAsync();
        }
    }
}
