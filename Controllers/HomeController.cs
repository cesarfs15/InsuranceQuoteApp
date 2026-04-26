using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace InsuranceQuoteApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Step1", "Quote");
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            _logger.LogError("Error page reached. TraceId: {TraceId}", Activity.Current?.Id ?? HttpContext.TraceIdentifier);
            return View();
        }
    }
}
