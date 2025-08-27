using BookingManagementSystem.Application.DTOs.Requests.SystemUserRequest;
using BookingManagementSystem.Domain.Entities;

namespace BookingManagementSystem.Application.Interfaces.Services.SystemUserService
{
    public interface IPasswordHasher
    {
        public string Hash(SystemUserRequestDto systemUserRequest);
        public bool VerifyPassword(SystemUser systemUser, SystemUserRequestDto systemUserRequest);
    }
}
