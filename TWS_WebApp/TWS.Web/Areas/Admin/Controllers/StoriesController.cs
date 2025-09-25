using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TWS.Web.Areas.Admin.ViewModels;
using TWS.Web.Data;
using TWS.Web.Models;
using TWS.Web.Services;

namespace TWS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class StoriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHtmlSanitizerService _sanitizer;

        public StoriesController(ApplicationDbContext context, IHtmlSanitizerService sanitizer)
        {
            _context = context;
            _sanitizer = sanitizer;
        }

        public async Task<IActionResult> Index(int page = 1, int themePage = 1, int seriesPage = 1, int pageSize = 20)
        {
            var stories = _context.Stories
                .Include(s => s.Themes)
                .Include(s => s.Broadcasts)
                .OrderByDescending(s => s.PublishDate);

            var themes = _context.Themes
                .Include(t => t.Stories)
                .OrderBy(t => t.Name);

            var series = _context.Series
                .Include(s => s.Stories)
                .OrderBy(s => s.Name);

            var model = new ContentDashboardViewModel
            {
                Stories = await PaginatedList<Story>.CreateAsync(stories, page, pageSize),
                Themes = await PaginatedList<Theme>.CreateAsync(themes, themePage, 50),
                Series = await PaginatedList<Series>.CreateAsync(series, seriesPage, 10)
            };

            return View(model);
        }

        // GET: Admin/Stories/Create
        public async Task<IActionResult> Create()
        {
            var vm = new StoryViewModel
            {
                PublishDate = DateTime.Today,
                AvailableThemes = await _context.Themes.ToListAsync(),
                AvailableSeries = await _context.Series.ToListAsync()
            };
            return View(vm);
        }

        // POST: Admin/Stories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StoryViewModel vm, string? schedule)
        {
            if (ModelState.IsValid)
            {
                var story = new Story
                {
                    Title = _sanitizer.Sanitize(vm.Title ?? ""),
                    PublishDate = vm.PublishDate,
                    Synopsis = _sanitizer.Sanitize(vm.Synopsis ?? ""),
                    ImageUrl = vm.ImageUrl,
                    AudioUrl = vm.AudioUrl,
                    FullText = _sanitizer.Sanitize(vm.FullText ?? ""),
                    SeriesId = vm.SeriesId,
                    SeriesOrder = vm.SeriesOrder,
                    IsSeriesFinale = vm.IsSeriesFinale
                };

                // Attach selected themes
                if (vm.SelectedThemeIds != null && vm.SelectedThemeIds.Any())
                {
                    story.Themes = await _context.Themes
                        .Where(t => vm.SelectedThemeIds.Contains(t.ThemeId))
                        .ToListAsync();
                }

                _context.Stories.Add(story);
                await _context.SaveChangesAsync();

                if (!string.IsNullOrEmpty(schedule))
                {
                    return RedirectToAction("Schedule", "Broadcasts", new { area = "Admin", storyId = story.Id });
                }

                return RedirectToAction(nameof(Index));
            }

            // Reload data if validation failed
            vm.AvailableThemes = await _context.Themes.ToListAsync();
            vm.AvailableSeries = await _context.Series.ToListAsync();
            return View(vm);
        }

        // GET: Admin/Stories/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var story = await _context.Stories
                .Include(s => s.Themes)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (story == null) return NotFound();

            var vm = new StoryViewModel
            {
                Id = story.Id,
                Title = story.Title,
                PublishDate = story.PublishDate,
                Synopsis = story.Synopsis,
                ImageUrl = story.ImageUrl,
                AudioUrl = story.AudioUrl,
                FullText = story.FullText,
                SeriesId = story.SeriesId,
                SeriesOrder = story.SeriesOrder,
                IsSeriesFinale = story.IsSeriesFinale,
                SelectedThemeIds = story.Themes.Select(t => t.ThemeId).ToList(),
                AvailableThemes = await _context.Themes.ToListAsync(),
                AvailableSeries = await _context.Series.ToListAsync()
            };

            return View(vm);
        }

        // POST: Admin/Stories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StoryViewModel vm)
        {
            if (id != vm.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var story = await _context.Stories
                    .Include(s => s.Themes)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (story == null) return NotFound();

                // Update scalar properties
                story.Title = _sanitizer.Sanitize(vm.Title ?? "");
                story.PublishDate = vm.PublishDate;
                story.Synopsis = _sanitizer.Sanitize(vm.Synopsis ?? "");
                story.ImageUrl = vm.ImageUrl;
                story.AudioUrl = vm.AudioUrl;
                story.FullText = _sanitizer.Sanitize(vm.FullText ?? "");
                story.SeriesId = vm.SeriesId;
                story.SeriesOrder = vm.SeriesOrder;
                story.IsSeriesFinale = vm.IsSeriesFinale;

                // Update themes
                story.Themes.Clear();
                if (vm.SelectedThemeIds != null && vm.SelectedThemeIds.Any())
                {
                    var selectedThemes = await _context.Themes
                        .Where(t => vm.SelectedThemeIds.Contains(t.ThemeId))
                        .ToListAsync();
                    foreach (var theme in selectedThemes)
                        story.Themes.Add(theme);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            vm.AvailableThemes = await _context.Themes.ToListAsync();
            vm.AvailableSeries = await _context.Series.ToListAsync();
            return View(vm);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var story = await _context.Stories.FindAsync(id);
            if (story == null)
            {
                return NotFound();
            }
            
            var vm = new StoryViewModel
            {
                Id = story.Id,
                Title = story.Title,
                PublishDate = story.PublishDate
            };
            
            return View(vm);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var story = await _context.Stories.FindAsync(id);
            if (story != null)
            {
                _context.Stories.Remove(story);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
