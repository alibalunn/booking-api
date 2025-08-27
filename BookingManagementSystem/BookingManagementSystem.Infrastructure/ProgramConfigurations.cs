using BookingManagementSystem.Application.Interfaces.Policies;
using BookingManagementSystem.Infrastructure.Policies;
using Microsoft.Extensions.DependencyInjection;

namespace BookingManagementSystem.Infrastructure
{
    public static class ProgramConfigurations
    {
        public static void AddInfrastructureConfigurations(this IServiceCollection services)
        {
            services.AddRepositories();
            services.AddPolicies();
        }

        private static void AddRepositories(this IServiceCollection services)
        {

        }

        private static void AddPolicies(this IServiceCollection services)
        {
            services.AddScoped<IRefreshTokenPolicy, RefreshTokenPolicy>();
            services.AddScoped<ISystemUserPolicy, SystemUserPolicy>();
        }
    }
}
