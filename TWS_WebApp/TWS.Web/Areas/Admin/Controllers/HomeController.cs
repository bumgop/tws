using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TWS.Web.Controllers;
using TWS.Web.Data;

namespace TWS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Editor")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.StoryCount = await _context.Stories.CountAsync();
            ViewBag.BroadcastCount = await _context.Broadcasts.CountAsync();
            ViewBag.VisitorCount = 0; //placeholder

            return View();
        }
    }
}
