using Microsoft.IdentityModel.Tokens;

namespace BookingManagementSystem.Application.Services.TokenService.AccessToken
{
    public class AccessTokenOptions
    {
        public string SecretKey { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int ExpirationMinutes { get; set; }
        public string SecurityAlgorithm { get; set; } = SecurityAlgorithms.HmacSha256;
    }
}
