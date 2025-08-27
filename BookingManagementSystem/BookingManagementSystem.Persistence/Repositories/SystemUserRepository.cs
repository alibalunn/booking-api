using BookingManagementSystem.Application.DTOs.Requests.SystemUserRequest;
using BookingManagementSystem.Application.Interfaces.Repositories;
using BookingManagementSystem.Application.Interfaces.Services.Filters;
using BookingManagementSystem.Application.Services.Filters;
using BookingManagementSystem.Domain.Entities;
using BookingManagementSystem.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace BookingManagementSystem.Persistence.Repositories
{
    public class SystemUserRepository : Repository<SystemUser>, ISystemUserRepository
    {
        public SystemUserRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<int> ExecuteUpdateAsync(int userId, SystemUserRequestDto user)
        {
            return await Table
                .Where(su => su.Id == userId)
                .ExecuteUpdateAsync(u => u
                .SetProperty(x => x.UserName, user.UserName)
                .SetProperty(x => x.Role, user.Role)
                .SetProperty(x => x.HashedPassword, user.Password));
        }

        public async Task<SystemUser?> GetByUserNameAsync(string username)
            => await Table.FirstOrDefaultAsync(su => su.UserName == username);

        public async Task<ICollection<SystemUser>> GetFilteredUsersAsync(SystemUserFilterRequestDto filterRequestDto)
        {
            var query = GetFilteredSystemUsersAsQuaryable(builder =>
            {
                builder
                .SetProperty(su => su.UserName)
                .NonCapitalize()
                .Contains(filterRequestDto.UserName)
                .WithPagination(filterRequestDto.PageNumber, filterRequestDto.PageSize);

                if (!string.IsNullOrEmpty(filterRequestDto.Role))
                {
                    builder
                    .SetProperty(su => su.Role)
                    .Where(su => su.Role == filterRequestDto.Role);
                }
            }); 

            return await query.ToListAsync();
        }

        private IQueryable<SystemUser> GetFilteredSystemUsersAsQuaryable(Action<IFilterBuilder<SystemUser>> buildFilter)
        {
            var builder = new FilterBuilder<SystemUser>(Table);
            buildFilter(builder);

            return builder.Build();
        }
    }
}
