using System.Diagnostics;
using C48GYM_System_FrontRepo.Services.Interfaces;
using C48GYM_System_FrontRepo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace C48GYM_System_FrontRepo.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAnalyticsService _analyticsService;

        public HomeController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var analytics = await _analyticsService.GetAnalyticsAsync(ct);
            return View(analytics);
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
