using BookingManagementSystem.Application.DTOs.Requests.SystemUserRequest;
using BookingManagementSystem.Domain.Entities;

namespace BookingManagementSystem.Application.Interfaces.Repositories
{
    public interface ISystemUserRepository : IRepository<SystemUser>
    {
        public Task<SystemUser?> GetByUserNameAsync(string username);
        public Task<ICollection<SystemUser>> GetFilteredUsersAsync(SystemUserFilterRequestDto filterRequestDto);
        public Task<int> ExecuteUpdateAsync(int userId, SystemUserRequestDto user);
    }
}
