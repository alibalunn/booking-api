using Microsoft.IdentityModel.Tokens;

namespace BookingManagementSystem.Application.Services.TokenService
{
    public class RefreshTokenOptions
    {
        public int ExpirationDays { get; set; }
        public int MaxRetryCount { get; set; }
        public string SecretKey { get; set; }
        public string SecurityAlgorithm { get; set; } = SecurityAlgorithms.HmacSha256;
        public string Issuer { get; set; }
        public string Audience { get; set; }
    }
}
