using BookingManagementSystem.Application.DTOs.Requests.SystemUserRequest;
using BookingManagementSystem.Application.DTOs.Responses;

namespace BookingManagementSystem.Application.Interfaces.Managers
{
    public interface ISystemUserManager
    {
        public Task AddNewUserAsync(SystemUserRequestDto systemUserRequest);
        public Task RemoveSystemUserAsync(int userId);
        public Task UpdateSystemUserAsync(int id, SystemUserRequestDto user);
        public Task<SystemUserResponseDto> GetSystemUserByIdAsync(int id);
        public Task<ICollection<SystemUserResponseDto>> GetFilteredSystemUsersAsync(SystemUserFilterRequestDto filter);
    }
}
