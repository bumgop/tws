using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TWS.Web.Data;
using TWS.Web.Models;
using TWS.Web.Services;
namespace TWS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SeriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHtmlSanitizerService _sanitizer;

        public SeriesController(ApplicationDbContext context, IHtmlSanitizerService sanitizer)
        {
            _context = context;
            _sanitizer = sanitizer;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAjax([FromBody] Series series)
        {
            if (string.IsNullOrWhiteSpace(series.Name))
                return BadRequest("Name required");

            series.Name = _sanitizer.Sanitize(series.Name.Trim());

            if (await _context.Series.AnyAsync(s => s.Name == series.Name))
                return BadRequest(new { success = false, message = "Series already exists." });

            _context.Series.Add(series);
            await _context.SaveChangesAsync();

            return Json(new { series.SeriesId, series.Name });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] Series series)
        {
            if (ModelState.IsValid)
            {
                series.Name = _sanitizer.Sanitize(series.Name ?? "");
                _context.Series.Add(series);
                await _context.SaveChangesAsync();
                return Json(new { success = true, series });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromForm] Series series)
        {
            if (ModelState.IsValid)
            {
                series.Name = _sanitizer.Sanitize(series.Name ?? "");
                _context.Update(series);
                await _context.SaveChangesAsync();
                return Json(new { success = true, series });
            }
            return Json(new { success = false });
        }

        [HttpGet]
        public async Task<IActionResult> GetSeriesStories(int id)
        {
            var series = await _context.Series
                .Include(s => s.Stories)
                .FirstOrDefaultAsync(s => s.SeriesId == id);

            if (series == null)
                return Json(new { success = false });

            var stories = series.Stories.Select(s => new { s.Id, s.Title }).ToList();
            return Json(new { success = true, stories, seriesName = series.Name });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, bool removeFromStories = false)
        {
            var series = await _context.Series
                .Include(s => s.Stories)
                .FirstOrDefaultAsync(s => s.SeriesId == id);

            if (series == null)
                return Json(new { success = false, message = "Series not found." });

            if (series.Stories.Any() && !removeFromStories)
                return Json(new { success = false, message = "Series is in use by stories and cannot be deleted." });

            if (removeFromStories)
            {
                foreach (var story in series.Stories.ToList())
                {
                    story.SeriesId = null;
                    story.SeriesOrder = null;
                    story.IsSeriesFinale = false;
                }
            }

            _context.Series.Remove(series);
            await _context.SaveChangesAsync();
            return Json(new { success = true, id });
        }
    }
}
