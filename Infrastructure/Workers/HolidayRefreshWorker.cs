// Infrastructure/Workers/HolidayRefreshWorker.cs
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using LocomotiveManagement.Services.Holidays;

namespace LocomotiveManagement.Infrastructure.Workers
{
    public sealed class HolidayRefreshWorker : BackgroundService
    {
        private readonly INationalHolidaySyncService _sync;
        private readonly ILogger<HolidayRefreshWorker> _log;

        public HolidayRefreshWorker(INationalHolidaySyncService sync, ILogger<HolidayRefreshWorker> log)
        {
            _sync = sync;
            _log = log;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Run("startup", stoppingToken);
            var last = (Year: DateTime.UtcNow.Year, Month: DateTime.UtcNow.Month);

            while (!stoppingToken.IsCancellationRequested)
            {
                try { await Task.Delay(TimeSpan.FromHours(24), stoppingToken); } catch { }
                var now = DateTime.UtcNow;
                if (now.Year != last.Year || now.Month != last.Month)
                {
                    await Run("monthly", stoppingToken);
                    last = (now.Year, now.Month);
                }
            }
        }

        private async Task Run(string reason, CancellationToken ct)
        {
            try
            {
                var n = await _sync.EnsureCurrentAndNextYearAsync("BG", overwrite: false, ct);
                _log.LogInformation("Holiday sync ({Reason}) done. Upserts: {Count}", reason, n);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Holiday sync failed ({Reason})", reason);
            }
        }
    }
}