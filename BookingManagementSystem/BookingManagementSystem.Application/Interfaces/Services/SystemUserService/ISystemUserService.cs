using BookingManagementSystem.Application.DTOs.Requests.SystemUserRequest;
using BookingManagementSystem.Application.DTOs.Responses;

namespace BookingManagementSystem.Application.Interfaces.Services.SystemUserService
{
    public interface ISystemUserService
    {
        public Task ValidateCredentialsAsync(SystemUserRequestDto systemUserRequest);
        public Task AddAsync(SystemUserRequestDto systemUserRequest);
        public Task RemoveAsync(int id);
        public Task UpdateAsync(int id, SystemUserRequestDto user);
        public Task<SystemUserResponseDto> GetSystemUserByIdAsync(int id);
        public Task<ICollection<SystemUserResponseDto>> GetFilteredUsersAsync(SystemUserFilterRequestDto filter);
    }
}
