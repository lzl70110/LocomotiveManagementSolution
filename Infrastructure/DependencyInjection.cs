using LocomotiveManagement.Data;
using LocomotiveManagement.Infrastructure.Holidays;
using LocomotiveManagement.Infrastructure.Seeding;
using LocomotiveManagement.Infrastructure.Services;
using LocomotiveManagement.Infrastructure.Workers;
using LocomotiveManagement.Services.Holidays;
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

            // Existing services
            services.AddScoped<ILocomotiveReadService, LocomotiveReadService>();

            // Holidays sync (HttpClient for Nager.Date) + background worker
            services.AddHttpClient<INationalHolidaySyncService, NationalHolidaySyncService>(c =>
            {
                c.BaseAddress = new Uri("https://date.nager.at/api/v3/");
                c.Timeout = TimeSpan.FromSeconds(20);
            });

            services.AddHostedService<HolidayRefreshWorker>();
            services.Configure<SeedOptions>(config.GetSection("Seed"));
            services.AddScoped<ILocomotiveSeeder, LocomotiveSeeder>();
            services.AddHostedService<SeedRunner>();

            return services;
        }
    }
}