using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TWS.Web.Models;

namespace TWS.Web.Areas.Admin.ViewModels
{
    public class StoryViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime PublishDate { get; set; }

        public string Synopsis { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string? AudioUrl { get; set; } = string.Empty;
        public string? FullText { get; set; } = string.Empty;

        public int? SeriesId { get; set; }
        public List<Series> AvailableSeries { get; set; } = new();
        public int? SeriesOrder { get; set; }
        public bool IsSeriesFinale { get; set; }

        public List<int> SelectedThemeIds { get; set; } = new();
        public List<Theme> AvailableThemes { get; set; } = new();
    }
}
