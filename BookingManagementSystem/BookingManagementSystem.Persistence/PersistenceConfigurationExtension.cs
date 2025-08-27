using BookingManagementSystem.Application.Interfaces.Repositories;
using BookingManagementSystem.Infrastructure.Repositories;
using BookingManagementSystem.Persistence.Contexts;
using BookingManagementSystem.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookingManagementSystem.Persistence
{
    public static class PersistenceConfigurationExtension
    {
        public static void AddPersistenceConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbConfiguration(configuration);
            services.AddPersistenceRepositories();
        }

        private static void AddDbConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<BookingDbContext>(options =>
            {
                string? connectionString = configuration.GetConnectionString("ConnectionString");

                options.UseSqlServer(connectionString);
            });
        }

        private static void AddPersistenceRepositories(this IServiceCollection services)
        {
            services.AddScoped<ISystemUserRepository, SystemUserRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
        }
    }
}
