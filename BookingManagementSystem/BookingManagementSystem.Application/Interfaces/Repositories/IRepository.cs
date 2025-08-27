using BookingManagementSystem.Domain.Entities;

namespace BookingManagementSystem.Application.Interfaces.Repositories
{
    public interface IRepository<T> where T : BaseEntity
    {
        public Task AddAsync(T entity);
        public Task UpdateAsync(T entity);
        public Task DeleteAsync(T entity);
        public Task DeleteById(int id);
        public Task<IEnumerable<T>> GetAllAsync();
        public Task<T?> GetByIdAsync(int id);
        public Task<int> ExecuteDeleteAsync(int id);
    }
}
