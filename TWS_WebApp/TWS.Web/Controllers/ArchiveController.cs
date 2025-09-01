using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TWS.Web.Data;
using TWS.Web.Models;

namespace TWS.Web.Controllers
{
    public class ArchiveController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ArchiveController> _logger;

        public ArchiveController(ILogger<ArchiveController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
        {
            var archive = _context.Broadcasts
                .Include(b => b.Story)
                .ThenInclude(s => s.Themes)
                .OrderByDescending(b => b.BroadcastDate);

            var stories = await PaginatedList<Broadcast>.CreateAsync(archive, page, pageSize);
            
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView(stories);
            return View(stories);
        }

        public IActionResult Story()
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
