using BookingManagementSystem.Application.Services.TokenService.AccessToken;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace BookingManagementSystem.Application
{
    public static class SecurityExtension
    {
        public static void AddSecurityConfigurations(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddJwtSecurity(configuration);
            services.AddValidationParameterService(configuration);
        }

        private static void AddJwtSecurity(this IServiceCollection services, IConfiguration configuration)
        {
            
            var tokenValidationParameters = services.GetTokenValidationParameters(configuration);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = tokenValidationParameters;
            });
        }

        private static void AddValidationParameterService(this IServiceCollection services, IConfiguration configuration)
        {
            var tokenValidaitonParameters = services.GetTokenValidationParameters(configuration);

            services.AddSingleton<TokenValidationParameters>(tokenValidaitonParameters);
        }

        private static AccessTokenOptions GetAccessTokenOptions(this IServiceCollection services, IConfiguration configuration)
        {
            var accessTokenSection = configuration.GetSection("Jwt");
            services.Configure<AccessTokenOptions>(accessTokenSection);

            return accessTokenSection.Get<AccessTokenOptions>();
        }

        private static TokenValidationParameters GetTokenValidationParameters(this IServiceCollection services, IConfiguration configuration)
        {
            var options = services.GetAccessTokenOptions(configuration);

            return new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = options.Issuer,
                ValidAudience = options.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SecretKey)),
                ClockSkew = TimeSpan.Zero
            };
        }
    }
}
