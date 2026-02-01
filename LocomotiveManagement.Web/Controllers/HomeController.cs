using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace LocomotiveManagement.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStringLocalizer _L;

        public HomeController(IStringLocalizerFactory factory)
        {
            // ВАЖНО: базово име = LocomotiveManagement.Web.SharedResource
            var baseName = "LocomotiveManagement.Web.SharedResource";
            var assemblyName = typeof(SharedResource).Assembly.GetName().Name!;
            _L = factory.Create(baseName, assemblyName);
        }

        public IActionResult Index()
        {
            ViewData["Title"] = _L["Home_WelcomeTitle"];
            ViewBag.Welcome = _L["Home_WelcomeText"];
            return View();
        }
    }
}