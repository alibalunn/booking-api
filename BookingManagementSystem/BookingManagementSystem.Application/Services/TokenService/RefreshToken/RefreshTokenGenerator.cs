using BookingManagementSystem.Application.Interfaces.Services.TokenService;
using System.Security.Cryptography;

namespace BookingManagementSystem.Application.Services.TokenService
{
    public class RefreshTokenGenerator : IRefreshTokenGenerator
    {
        public string GenerateToken()
        {
            byte[] randomNumber = new byte[32];
            using var generator = RandomNumberGenerator.Create();

            generator.GetBytes(randomNumber);

            return Convert.ToBase64String(randomNumber);
        }
    }
}
