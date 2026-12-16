// ----------------------------------------------------------------------------
// Owner   : gnsoni
// Project : MarketAnalysis
// Licence : MIT - see LICENSE in the repository root
// ----------------------------------------------------------------------------
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MarketAnalysis.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _environment;

        public HomeController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        /// <summary>
        /// Landing page: user's portfolio (stored in a browser cookie),
        /// rendered as cards with live quotes fetched client-side.
        /// </summary>
        public IActionResult Index() => View();

        /// <summary>
        /// Market page: the original one-page charting dashboard.
        /// </summary>
        public IActionResult Market() => View();

        public IActionResult About()
        {
            var licensePath = Path.Combine(_environment.ContentRootPath, "LICENSE");
            var licenseText = System.IO.File.Exists(licensePath)
                ? System.IO.File.ReadAllText(licensePath)
                : "License file not found.";

            ViewBag.LicenseText = licenseText;
            return View();
        }

        [Route("/Home/Error")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerFeature>();
            ViewBag.ErrorMessage = exceptionFeature?.Error?.Message ?? "An unexpected error occurred.";
            return View();
        }
    }
}
