using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LocomotiveManagement.Infrastructure.Seeding
{
    public sealed class SeedRunner : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHostEnvironment _env;

        public SeedRunner(IServiceScopeFactory scopeFactory, IHostEnvironment env)
        {
            _scopeFactory = scopeFactory;
            _env = env;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_env.IsDevelopment()) return;     // run only in Development

            using var scope = _scopeFactory.CreateScope(); // create DI scope
            var seeder = scope.ServiceProvider.GetRequiredService<ILocomotiveSeeder>();
            await seeder.SeedAsync(stoppingToken);
        }
    }
}