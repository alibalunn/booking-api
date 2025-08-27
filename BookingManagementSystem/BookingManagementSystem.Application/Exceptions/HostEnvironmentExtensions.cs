using Microsoft.Extensions.Hosting;

namespace BookingManagementSystem.Application.Exceptions
{
    public static class HostEnvironmentExtensions
    {
        public static bool IsDevelopmentOrQA(this IHostEnvironment env)
        {
            return env.IsDevelopment() || env.EnvironmentName.Equals("QA", StringComparison.OrdinalIgnoreCase);
        }
    }
}
