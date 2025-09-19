using Microsoft.AspNetCore.Mvc;
using TWS.Web.Models;

namespace TWS.Web.Areas.Admin.ViewModels
{
    public class ContentDashboardViewModel
    {
        public PaginatedList<Story> Stories { get; set; }
        public PaginatedList<Theme> Themes { get; set; }
        public PaginatedList<Series> Series { get; set; }
    }
}
