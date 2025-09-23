using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TWS.Web.Models;

namespace TWS.Web.Controllers
{
    public class ProgramsController : Controller
    {
        private readonly ILogger<DonateController> _logger;

        public ProgramsController(ILogger<DonateController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView();
            return View();
        }
        public IActionResult Event()
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView();
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
