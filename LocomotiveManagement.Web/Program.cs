using Microsoft.AspNetCore.Localization;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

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