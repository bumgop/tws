using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TWS.Web.Data;
using TWS.Web.Models;
using TWS.Web.ViewModels;

namespace TWS.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var latestBroadcast = await _context.Broadcasts
                .Include(b => b.Story)
                    .ThenInclude(s => s.Themes)
                .Include(b => b.Story.Series)
                .OrderByDescending(b => b.BroadcastDate)
                .FirstOrDefaultAsync();

            var relatedStories = new List<Story>();

            if (latestBroadcast?.Story != null)
            {
                var latestStory = latestBroadcast.Story;

                // Get broadcast story IDs first
                var broadcastStoryIds = await _context.Broadcasts.Select(b => b.StoryId).Distinct().ToListAsync();

                // First priority: Stories in the same series (only broadcast ones)
                if (latestStory.SeriesId.HasValue)
                {
                    relatedStories = await _context.Stories
                        .Include(s => s.Themes)
                        .Where(s => s.SeriesId == latestStory.SeriesId && 
                               s.Id != latestStory.Id && 
                               broadcastStoryIds.Contains(s.Id))
                        .OrderBy(s => s.SeriesOrder)
                        .Take(6)
                        .ToListAsync();
                }

                // If we need more stories, find by shared themes (only from broadcast stories)
                if (relatedStories.Count < 6)
                {
                    var latestThemeIds = latestStory.Themes.Select(t => t.ThemeId).ToList();
                    var additionalStories = await _context.Stories
                        .Include(s => s.Themes)
                        .Where(s => s.Id != latestStory.Id && 
                               !relatedStories.Select(rs => rs.Id).Contains(s.Id) &&
                               broadcastStoryIds.Contains(s.Id) &&
                               s.Themes.Any(t => latestThemeIds.Contains(t.ThemeId)))
                        .ToListAsync();

                    // Sort by theme type priority: Character -> Time Period -> General
                    var sortedByThemes = additionalStories
                        .Select(s => new {
                            Story = s,
                            SharedCharacterThemes = s.Themes.Count(t => latestThemeIds.Contains(t.ThemeId) && t.Type == ThemeType.Character),
                            SharedTimePeriodThemes = s.Themes.Count(t => latestThemeIds.Contains(t.ThemeId) && t.Type == ThemeType.TimePeriod),
                            SharedGeneralThemes = s.Themes.Count(t => latestThemeIds.Contains(t.ThemeId) && t.Type == ThemeType.General)
                        })
                        .OrderByDescending(x => x.SharedCharacterThemes)
                        .ThenByDescending(x => x.SharedTimePeriodThemes)
                        .ThenByDescending(x => x.SharedGeneralThemes)
                        .ThenByDescending(x => x.Story.PublishDate)
                        .Take(6 - relatedStories.Count)
                        .Select(x => x.Story)
                        .ToList();

                    relatedStories.AddRange(sortedByThemes);
                }
            }

            var testimonials = await _context.Testimonials.OrderBy(t => t.DisplayOrder).ToListAsync();

            var model = new HomeViewModel
            {
                LatestStory = latestBroadcast?.Story,
                RelatedStories = relatedStories
            };

            ViewBag.Testimonials = testimonials;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView(model);
            return View(model);
        }

        public async Task<IActionResult> AboutUs()
        {
            var staff = await _context.StaffMembers.OrderBy(s => s.DisplayOrder).ToListAsync();
            ViewBag.Staff = staff;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView();
            return View();
        }
        public IActionResult Programs()
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView();
            return View();
        }
        public IActionResult Donations()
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
