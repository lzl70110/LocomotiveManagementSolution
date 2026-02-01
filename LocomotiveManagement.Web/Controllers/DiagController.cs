using System.Globalization;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace LocomotiveManagement.Web.Controllers
    {
    // Diagnostics controller for quick checks (safe to keep in repo).
    // Uncomment the EnvironmentFilter to restrict to Development only.
    // [Microsoft.AspNetCore.Mvc.Filters.ServiceFilter(typeof(Microsoft.AspNetCore.Mvc.Filters.DeveloperExceptionPageFilter))]
    public class DiagController : Controller
        {
        private readonly IStringLocalizer<SharedResource> _L;

        public DiagController(IStringLocalizer<SharedResource> localizer)
            {
            _L = localizer;
            }

        // GET /Diag/Culture
        // Shows current culture and UI culture.
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Culture()
            {
            var ui = CultureInfo.CurrentUICulture.Name;
            var culture = CultureInfo.CurrentCulture.Name;
            return Content($"Culture={culture}; UICulture={ui}", "text/plain; charset=utf-8");
            }

        // GET /Diag/Shared
        // Resolves a few common shared keys to verify localization is wired.
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Shared()
            {
            // NOTE: Use keys that actually exist in SharedResource.*.resx
            var lines = new[]
            {
                $"App_Title: {_L["App_Title"]}",
                $"Nav_Brand: {_L["Nav_Brand"]}",
                $"Nav_Home:  {_L["Nav_Home"]}",
                // If you add these keys in .resx, you can also print:
                // $"Lang_BG:   {_L["Lang_BG"]}",
                // $"Lang_EN:   {_L["Lang_EN"]}",
            };

            return Content(string.Join(Environment.NewLine, lines), "text/plain; charset=utf-8");
            }

        // GET /Diag/Embedded
        // Lists embedded resource names in the current web assembly.
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Embedded()
            {
            var asm = Assembly.GetExecutingAssembly();
            var resourceNames = asm.GetManifestResourceNames();

            if (resourceNames.Length == 0)
                return Content("No embedded resources found in the web assembly.", "text/plain; charset=utf-8");

            var header = $"Assembly: {asm.GetName().Name}\nEmbedded resources ({resourceNames.Length}):";
            var body = string.Join("\n", resourceNames.OrderBy(n => n));
            return Content($"{header}\n{body}", "text/plain; charset=utf-8");
            }

        // GET /Diag/Satellites
        // Verifies satellite assembly presence for specific cultures.
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Satellites()
            {
            var baseDir = AppContext.BaseDirectory; // e.g., bin/Debug/net8.0/
            var cultures = new[] { "bg-BG", "en-US" };
            var asmName = typeof(SharedResource).Assembly.GetName().Name!;
            var lines = new List<string> { $"BaseDir: {baseDir}" };

            foreach (var c in cultures)
                {
                var path = Path.Combine(baseDir, c, $"{asmName}.resources.dll");
                lines.Add($"{c}: {(System.IO.File.Exists(path) ? "FOUND" : "MISSING")} → {path}");
                }

            return Content(string.Join(Environment.NewLine, lines), "text/plain; charset=utf-8");
            }
        }
    }