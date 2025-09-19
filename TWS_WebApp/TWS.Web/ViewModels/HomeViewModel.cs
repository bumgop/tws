using TWS.Web.Models;

namespace TWS.Web.ViewModels
{
    public class HomeViewModel
    {
        public Story? LatestStory { get; set; }
        public List<Story> RelatedStories { get; set; } = new();
    }
}