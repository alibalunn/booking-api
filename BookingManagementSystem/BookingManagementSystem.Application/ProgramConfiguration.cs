using BookingManagementSystem.Application.Interfaces.Managers;
using BookingManagementSystem.Application.Interfaces.Services.EmployeeService;
using BookingManagementSystem.Application.Interfaces.Services.ProductService;
using BookingManagementSystem.Application.Interfaces.Services.StockService;
using BookingManagementSystem.Application.Interfaces.Services.SystemUserService;
using BookingManagementSystem.Application.Interfaces.Services.TokenService;
using BookingManagementSystem.Application.Managers;
using BookingManagementSystem.Application.Services.EmployeeService;
using BookingManagementSystem.Application.Services.ProductService;
using BookingManagementSystem.Application.Services.StockService;
using BookingManagementSystem.Application.Services.SystemUserService;
using BookingManagementSystem.Application.Services.TokenService;
using BookingManagementSystem.Application.Services.TokenService.AccessToken;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookingManagementSystem.Application
{
    public static class ProgramConfiguration
    {
        public static void AddApplicationConfigurations(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddJwtConfigurationOptions(configuration);
            services.AddServices();
            services.AddManagers();
        }

        private static void AddJwtConfigurationOptions(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AccessTokenOptions>(configuration.GetSection("Jwt"));
            services.Configure<RefreshTokenOptions>(configuration.GetSection("RefreshToken"));
        }
        private static void AddServices(this IServiceCollection services)
        {
            services.AddScoped<IAccessTokenBuilder, AccessTokenBuilder>();
            services.AddScoped<IRefreshTokenGenerator, RefreshTokenGenerator>();
            services.AddScoped<ITokenValidator, TokenValidator>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IRefreshTokenService, RefreshTokenService>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<ISystemUserService, SystemUserService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IStockService, StockService>();
        }

        private static void AddManagers(this IServiceCollection services)
        {
            services.AddScoped<IAuthManager, AuthManager>();
            services.AddScoped<ISystemUserManager, SystemUserManager>();
            services.AddScoped<IEmployeeManager, EmployeeManager>();
            services.AddScoped<IProductManager, ProductManager>();
        }
    }
}
