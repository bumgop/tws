using TWS.Web.Models;

namespace TWS.Web.Services
{
    public interface ISiteContentService
    {
        Task<string> GetContentAsync(string page, string elementKey);
        Task<SiteContent?> GetSiteContentAsync(string page, string elementKey);
        Task<SiteContent?> GetSiteContentAsync(int id);
        Task<Dictionary<string, string>> GetPageContentAsync(string page);
        Task<List<SiteContent>> GetAllContentAsync();
        Task UpdateContentAsync(int id, string newContent, string modifiedBy);
        void InvalidateCache(string page, string elementKey);
    }
}
