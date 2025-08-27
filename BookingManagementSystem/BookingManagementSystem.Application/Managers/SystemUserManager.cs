using BookingManagementSystem.Application.DTOs.Requests.SystemUserRequest;
using BookingManagementSystem.Application.DTOs.Responses;
using BookingManagementSystem.Application.Interfaces.Managers;
using BookingManagementSystem.Application.Interfaces.Services.SystemUserService;

namespace BookingManagementSystem.Application.Managers
{
    public class SystemUserManager : ISystemUserManager
    {
        private readonly ISystemUserService _systemUserService;
        public SystemUserManager(ISystemUserService systemUserService)
        {
            _systemUserService = systemUserService;
        }

        public async Task AddNewUserAsync(SystemUserRequestDto systemUserRequest)
        {
            await _systemUserService.AddAsync(systemUserRequest);
        }

        public async Task<ICollection<SystemUserResponseDto>> GetFilteredSystemUsersAsync(SystemUserFilterRequestDto filter)
            => await _systemUserService.GetFilteredUsersAsync(filter);

        public async Task<SystemUserResponseDto> GetSystemUserByIdAsync(int id)
            => await _systemUserService.GetSystemUserByIdAsync(id);

        public async Task RemoveSystemUserAsync(int userId)
        {
            await _systemUserService.RemoveAsync(userId);
        }

        public async Task UpdateSystemUserAsync(int id, SystemUserRequestDto user)
        {
            await _systemUserService.UpdateAsync(id, user);
        }
    }
}
