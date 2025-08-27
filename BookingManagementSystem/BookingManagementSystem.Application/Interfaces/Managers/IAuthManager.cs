using BookingManagementSystem.Application.DTOs.Requests.SystemUserRequest;
using BookingManagementSystem.Application.DTOs.Responses;
using BookingManagementSystem.Domain.Entities;

namespace BookingManagementSystem.Application.Interfaces.Managers
{
    public interface IAuthManager
    {
        public Task<TokenResponseDTO> LoginAsync(SystemUserRequestDto systemUserRequest); // TokenValidator will use on here
        public Task RegisterAsync();
        public Task LogoutAsync(string refreshToken);
        public Task ResetPasswordAsync();
        public string ReGenerateAccessToken(string refreshToken);
    }
}
