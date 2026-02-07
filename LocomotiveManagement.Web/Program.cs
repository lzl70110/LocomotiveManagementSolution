using System.Globalization;
using LocomotiveManagement.Data;
using LocomotiveManagement.Infrastructure.Holidays;
using LocomotiveManagement.Infrastructure.Workers;
using LocomotiveManagement.Services.Holidays;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("DevConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services
    .AddDbContext<AppDbContext>(options =>
    {
        options.UseSqlServer(connectionString);
    });


builder.Services.AddScoped<INationalHolidaySyncService, NationalHolidaySyncService>();
builder.Services.AddHttpClient();
builder.Services.AddHostedService<HolidayRefreshWorker>();

// Enable localization services (resources are embedded; no ResourcesPath needed)
builder.Services.AddLocalization();

// MVC with view and DataAnnotations localization
builder.Services
    .AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

// Needed by language switcher partial to read current URL
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Supported cultures
var supportedCultures = new[]
{
    new CultureInfo("bg-BG"),
    new CultureInfo("en-US")
};

// Request localization options (default bg-BG)
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("bg-BG"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

// Culture from cookie first, then query string
localizationOptions.RequestCultureProviders.Clear();
localizationOptions.RequestCultureProviders.Add(new CookieRequestCultureProvider());
localizationOptions.RequestCultureProviders.Add(new QueryStringRequestCultureProvider());

  
app.UseRequestLocalization(localizationOptions);

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();

public sealed class HolidayRefreshWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<HolidayRefreshWorker> _log;

    public HolidayRefreshWorker(IServiceScopeFactory scopeFactory, ILogger<HolidayRefreshWorker> log)
    {
        _scopeFactory = scopeFactory;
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
            using var scope = _scopeFactory.CreateScope();
            var sync = scope.ServiceProvider.GetRequiredService<INationalHolidaySyncService>();
            var n = await sync.EnsureCurrentAndNextYearAsync("BG", overwrite: false, ct);
            _log.LogInformation("Holiday sync ({Reason}) done. Upserts: {Count}", reason, n);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Holiday sync failed ({Reason})", reason);
        }
    }
}