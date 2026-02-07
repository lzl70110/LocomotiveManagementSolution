using LocomotiveManagement.Data;
using LocomotiveManagement.Infrastructure.Services;
using LocomotiveManagement.Services.Core.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LocomotiveManagement.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            var conn = config.GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException("Missing connection string 'DefaultConnection'.");

            services.AddDbContext<AppDbContext>(o => o.UseSqlServer(conn));

            // services
            services.AddScoped<ILocomotiveReadService, LocomotiveReadService>();

            return services;
        }
    }
}