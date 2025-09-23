using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TWS.Web.Areas.Admin.ViewModels;
using TWS.Web.Data;
using TWS.Web.Models;
namespace TWS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BroadcastsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BroadcastsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
        {
            var broadcasts = _context.Broadcasts
                .Include(b => b.Story)
                .OrderByDescending(b => b.BroadcastDate);

            var paginatedBroadcasts = await PaginatedList<Broadcast>.CreateAsync(broadcasts, page, pageSize);
            return View(paginatedBroadcasts);
        }

        public async Task<IActionResult> Schedule(int? storyId = null)
        {
            var vm = new ScheduleBroadcastViewModel
            {
                BroadcastDate = DateTime.Now,
                BroadcastTime = new TimeSpan(9, 0, 0), // 9:00 AM
                IsRepeat = false // default
            };

            // Only show stories that have never been broadcast
            var broadcastedStoryIds = await _context.Broadcasts.Select(b => b.StoryId).Distinct().ToListAsync();
            var availableStories = await _context.Stories
                .Where(s => !broadcastedStoryIds.Contains(s.Id))
                .OrderByDescending(s => s.PublishDate)
                .ToListAsync();

            vm.AvailableStories = availableStories
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Title,
                    Selected = (storyId.HasValue && s.Id == storyId.Value)
                }).ToList();

            if (storyId.HasValue)
                vm.StoryId = storyId.Value;

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> GetStoriesByRepeatStatus(bool isRepeat)
        {
            List<Story> stories;
            var broadcastedStoryIds = await _context.Broadcasts.Select(b => b.StoryId).Distinct().ToListAsync();

            if (isRepeat)
            {
                // Only stories that have been broadcast before
                stories = await _context.Stories
                    .Where(s => broadcastedStoryIds.Contains(s.Id))
                    .OrderByDescending(s => s.PublishDate)
                    .ToListAsync();
            }
            else
            {
                // Only stories that have never been broadcast
                stories = await _context.Stories
                    .Where(s => !broadcastedStoryIds.Contains(s.Id))
                    .OrderByDescending(s => s.PublishDate)
                    .ToListAsync();
            }

            var result = stories.Select(s => new { value = s.Id, text = s.Title }).ToList();
            return Json(result);
        }

        private async Task LoadAvailableStories(ScheduleBroadcastViewModel vm)
        {
            var broadcastedStoryIds = await _context.Broadcasts.Select(b => b.StoryId).Distinct().ToListAsync();
            List<Story> stories;

            if (vm.IsRepeat)
            {
                stories = await _context.Stories
                    .Where(s => broadcastedStoryIds.Contains(s.Id))
                    .OrderByDescending(s => s.PublishDate)
                    .ToListAsync();
            }
            else
            {
                stories = await _context.Stories
                    .Where(s => !broadcastedStoryIds.Contains(s.Id))
                    .OrderByDescending(s => s.PublishDate)
                    .ToListAsync();
            }

            vm.AvailableStories = stories
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Title
                }).ToList();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Schedule(ScheduleBroadcastViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadAvailableStories(vm);
                return View(vm);
            }

            var broadcastDateTime = vm.BroadcastDate.Date.Add(vm.BroadcastTime);

            var scheduledBroadcast = new ScheduledBroadcast
            {
                StoryId = vm.StoryId,
                ScheduledDateTime = broadcastDateTime,
                IsRepeat = vm.IsRepeat,
                EmailSubject = vm.EmailSubject,
                EmailBody = vm.EmailBody
            };

            _context.ScheduledBroadcasts.Add(scheduledBroadcast);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Stories", new { area = "Admin" });
        }
    }
}
