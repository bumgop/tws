using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using TWS.Web.Data;
using TWS.Web.Models;

namespace TWS.Web.Services
{
    public class SiteContentService : ISiteContentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly ILogger<SiteContentService> _logger;

        public SiteContentService(ApplicationDbContext context, IMemoryCache cache, ILogger<SiteContentService> logger)
        {
            _context = context;
            _cache = cache;
            _logger = logger;
        }

        public async Task<string> GetContentAsync(string page, string elementKey)
        {
            var cacheKey = $"sitecontent:{page}:{elementKey}";

            if (_cache.TryGetValue(cacheKey, out string? cachedContent) && cachedContent != null)
            {
                return cachedContent;
            }

            var content = await _context.SiteContent
                .Where(sc => sc.Page == page && sc.ElementKey == elementKey)
                .Select(sc => sc.Content)
                .FirstOrDefaultAsync();

            if (content != null)
            {
                _cache.Set(cacheKey, content, TimeSpan.FromMinutes(60));
            }

            return content ?? string.Empty;
        }

        public async Task<SiteContent?> GetSiteContentAsync(string page, string elementKey)
        {
            return await _context.SiteContent
                .AsNoTracking()
                .FirstOrDefaultAsync(sc => sc.Page == page && sc.ElementKey == elementKey);
        }

        public async Task<Dictionary<string, string>> GetPageContentAsync(string page)
        {
            var cacheKey = $"sitecontent:page:{page}";

            if (_cache.TryGetValue(cacheKey, out Dictionary<string, string>? cachedPage) && cachedPage != null)
            {
                return cachedPage;
            }

            var content = await _context.SiteContent
                .Where(sc => sc.Page == page)
                .AsNoTracking()
                .ToDictionaryAsync(sc => sc.ElementKey, sc => sc.Content);

            _cache.Set(cacheKey, content, TimeSpan.FromMinutes(60));

            return content;
        }

        public async Task<SiteContent?> GetSiteContentAsync(int id)
        {
            return await _context.SiteContent.FindAsync(id);
        }

        public async Task<List<SiteContent>> GetAllContentAsync()
        {
            return await _context.SiteContent
                .OrderBy(sc => sc.Page)
                .ThenBy(sc => sc.ElementKey)
                .ToListAsync();
        }

        public async Task UpdateContentAsync(int id, string newContent, string modifiedBy)
        {
            var content = await _context.SiteContent.FindAsync(id);
            if (content == null) return;

            content.Content = newContent;
            content.ModifiedBy = modifiedBy;
            content.LastModified = DateTime.UtcNow;
            content.Version++;

            await _context.SaveChangesAsync();
            InvalidateCache(content.Page, content.ElementKey);
        }

        public void InvalidateCache(string page, string elementKey)
        {
            var cacheKey = $"sitecontent:{page}:{elementKey}";
            _cache.Remove(cacheKey);
            _cache.Remove($"sitecontent:page:{page}");
            _logger.LogInformation("Cache invalidated for {Page}:{ElementKey}", page, elementKey);
        }
    }
}
