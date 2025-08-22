using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TWS.Web.Models;

namespace TWS.Web.Controllers
{
    public class ContentController : Controller
    {
        private readonly ILogger<ContentController> _logger;

        public ContentController(ILogger<ContentController> logger)
        {
            _logger = logger;
        }

        public IActionResult Archive()
        {
            return View();
        }

        public IActionResult Story()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
