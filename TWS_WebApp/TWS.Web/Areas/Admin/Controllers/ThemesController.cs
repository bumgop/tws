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
    public class ThemesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHtmlSanitizerService _sanitizer;

        public ThemesController(ApplicationDbContext context, IHtmlSanitizerService sanitizer)
        {
            _context = context;
            _sanitizer = sanitizer;
        }


        [HttpPost]
        public async Task<IActionResult> CreateAjax([FromBody] Theme theme)
        {
            if (string.IsNullOrWhiteSpace(theme.Name))
                return BadRequest("Name required");

            theme.Name = _sanitizer.Sanitize(theme.Name.Trim());

            if (await _context.Themes.AnyAsync(t => t.Name == theme.Name && t.Type == theme.Type))
                return BadRequest(new { success = false, message = "Theme already exists." });

            _context.Themes.Add(theme);
            await _context.SaveChangesAsync();

            return Json(new { themeId = theme.ThemeId, name = theme.Name, type = (int)theme.Type });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] Theme theme)
        {
            if (ModelState.IsValid)
            {
                theme.Name = _sanitizer.Sanitize(theme.Name ?? "");
                _context.Themes.Add(theme);
                await _context.SaveChangesAsync();
                return Json(new { success = true, theme });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromForm] Theme theme)
        {
            if (ModelState.IsValid)
            {
                theme.Name = _sanitizer.Sanitize(theme.Name ?? "");
                _context.Update(theme);
                await _context.SaveChangesAsync();
                return Json(new { success = true, theme });
            }
            return Json(new { success = false });
        }

        [HttpGet]
        public async Task<IActionResult> GetThemeStories(int id)
        {
            var theme = await _context.Themes
                .Include(t => t.Stories)
                .FirstOrDefaultAsync(t => t.ThemeId == id);

            if (theme == null)
                return Json(new { success = false });

            var stories = theme.Stories.Select(s => new { s.Id, s.Title }).ToList();
            return Json(new { success = true, stories, themeName = theme.Name });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, bool removeFromStories = false)
        {
            var theme = await _context.Themes
                .Include(t => t.Stories)
                .FirstOrDefaultAsync(t => t.ThemeId == id);

            if (theme == null)
                return Json(new { success = false, message = "Theme not found." });

            if (theme.Stories.Any() && !removeFromStories)
                return Json(new { success = false, message = "Theme is in use by stories and cannot be deleted." });

            if (removeFromStories)
            {
                theme.Stories.Clear();
            }

            _context.Themes.Remove(theme);
            await _context.SaveChangesAsync();
            return Json(new { success = true, id });
        }
    }
}
