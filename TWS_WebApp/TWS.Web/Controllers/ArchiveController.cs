using System.Diagnostics;
using System.Text.RegularExpressions;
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

        public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string themes = "", string query = "")
        {
            var broadcastQuery = _context.Broadcasts
                .Include(b => b.Story)
                .ThenInclude(s => s.Themes)
                .AsQueryable();

            // Apply search filter using FTS
            if (!string.IsNullOrEmpty(query))
            {
                var sanitizedQuery = SanitizeFtsQuery(query);
                if (!string.IsNullOrWhiteSpace(sanitizedQuery))
                {
                    var searchResults = await GetSearchResults(sanitizedQuery);
                    if (searchResults.Any())
                    {
                        broadcastQuery = broadcastQuery.Where(b => searchResults.Contains(b.Story.Id));
                    }
                }
            }

            // Apply theme filters
            if (!string.IsNullOrEmpty(themes))
            {
                var themeIds = themes.Split(',').Select(int.Parse).ToList();
                broadcastQuery = broadcastQuery.Where(b => b.Story.Themes.Any(t => themeIds.Contains(t.ThemeId)));
            }

            var archive = broadcastQuery.OrderByDescending(b => b.BroadcastDate);
            var stories = await PaginatedList<Broadcast>.CreateAsync(archive, page, pageSize);
            
            ViewBag.AllThemes = await _context.Themes.OrderBy(t => t.Name).ToListAsync();
            ViewBag.SelectedThemes = themes;
            ViewBag.SearchQuery = query;
            
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView(stories);
            return View(stories);
        }

        [HttpGet]
        public async Task<IActionResult> GetThemeCounts(string selectedThemes = "")
        {
            var selectedThemeIds = string.IsNullOrEmpty(selectedThemes) 
                ? new List<int>() 
                : selectedThemes.Split(',').Select(int.Parse).ToList();

            var themes = await _context.Themes.ToListAsync();
            var result = new List<object>();

            foreach (var theme in themes)
            {
                var testThemeIds = selectedThemeIds.Contains(theme.ThemeId) 
                    ? selectedThemeIds 
                    : selectedThemeIds.Concat(new[] { theme.ThemeId }).ToList();

                var count = await _context.Broadcasts
                    .Include(b => b.Story)
                    .ThenInclude(s => s.Themes)
                    .Where(b => testThemeIds.All(id => b.Story.Themes.Any(t => t.ThemeId == id)))
                    .CountAsync();

                result.Add(new { 
                    themeId = theme.ThemeId, 
                    name = theme.Name, 
                    type = theme.Type, 
                    count = count 
                });
            }

            return Json(result);
        }

        public async Task<IActionResult> Story(int id)
        {
            var story = await _context.Stories
                .Include(s => s.Themes)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (story == null)
                return NotFound();
                
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView(story);
            return View(story);
        }

        private async Task<List<int>> GetSearchResults(string sanitizedQuery)
        {
            try
            {
                var isSqlite = _context.Database.ProviderName == "Microsoft.EntityFrameworkCore.Sqlite";
                
                if (isSqlite)
                {
                    // SQLite FTS5 query
                    return await _context.Database.SqlQueryRaw<int>(
                        "SELECT rowid FROM StoriesFTS WHERE StoriesFTS MATCH {0}", sanitizedQuery)
                        .ToListAsync();
                }
                else
                {
                    // SQL Server Full-Text Search query
                    return await _context.Database.SqlQueryRaw<int>(
                        "SELECT Id FROM Stories WHERE CONTAINS((Title, Synopsis, FullText), {0})", sanitizedQuery)
                        .ToListAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Full-text search failed for query: {Query}", sanitizedQuery);
                // Fallback to LIKE search if FTS fails
                return await _context.Stories
                    .Where(s => s.Title.Contains(sanitizedQuery) || 
                               s.Synopsis.Contains(sanitizedQuery) || 
                               (s.FullText != null && s.FullText.Contains(sanitizedQuery)))
                    .Select(s => s.Id)
                    .ToListAsync();
            }
        }

        private static string SanitizeFtsQuery(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return string.Empty;

            // Remove or escape FTS special characters that cause syntax errors
            var sanitized = Regex.Replace(query.Trim(), @"[""'.*+\-(){}\[\]^~:;,!?&|<>=@#$%\\/]", " ")
                .Trim()
                .Replace("  ", " "); // Remove double spaces

            // Return empty if only whitespace remains
            return string.IsNullOrWhiteSpace(sanitized) ? string.Empty : sanitized;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
