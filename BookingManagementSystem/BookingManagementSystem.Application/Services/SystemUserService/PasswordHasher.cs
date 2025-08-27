using BookingManagementSystem.Application.Interfaces.Services.SystemUserService;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Text;
using BookingManagementSystem.Domain.Entities;
using BookingManagementSystem.Application.DTOs.Requests.SystemUserRequest;

namespace BookingManagementSystem.Application.Services.SystemUserService
{
    public class PasswordHasher : IPasswordHasher
    {   
        private string GenerateSalt(SystemUserRequestDto systemUserRequest)
        {
            return $"{systemUserRequest.Password}:{systemUserRequest.UserName}";
        }

        public string Hash(SystemUserRequestDto systemUserRequest)
        {
            var salt = GenerateSalt(systemUserRequest);
            byte[] hashedBytes = HashAndGetAsBytes(systemUserRequest.Password, salt);

            return Convert.ToBase64String(hashedBytes);
        }

        private byte[] HashAndGetAsBytes(string password, string salt)
        {
            return KeyDerivation.Pbkdf2(
                password: password!,
                salt: Encoding.UTF8.GetBytes(salt),
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8);
        }

        public bool VerifyPassword(SystemUser systemUser, SystemUserRequestDto systemUserRequest)
        {
            var hashedPassword = this.Hash(systemUserRequest);

            return systemUser.HashedPassword.Equals(systemUserRequest.Password);
        }
    }
}
