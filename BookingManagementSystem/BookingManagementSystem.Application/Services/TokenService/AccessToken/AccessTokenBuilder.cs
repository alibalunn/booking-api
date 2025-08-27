using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BookingManagementSystem.Application.Interfaces.Services.TokenService;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BookingManagementSystem.Application.Services.TokenService.AccessToken
{
    public class AccessTokenBuilder : IAccessTokenBuilder
    {
        private readonly AccessTokenOptions _options;
        public AccessTokenBuilder(IOptions<AccessTokenOptions> options)
        {
            _options = options.Value;
        }

        public string Build(string username)
        {
            var secretKeyBytes = Encoding.ASCII.GetBytes(_options.SecretKey);
            var symmetricSecurityKey = new SymmetricSecurityKey(secretKeyBytes);

            var dateTimeNow = DateTime.UtcNow;
            var expireTime = dateTimeNow.Add(TimeSpan.FromMinutes(500));

            JwtSecurityToken jwt = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: new List<Claim>
                {
                    new Claim("userName", username)
                },
                notBefore: dateTimeNow,
                expires: expireTime,
                signingCredentials: new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }
}
