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
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime PublishDate { get; set; }

        [StringLength(500, ErrorMessage = "Synopsis cannot exceed 500 characters")]
        public string Synopsis { get; set; } = string.Empty;
        
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string ImageUrl { get; set; } = string.Empty;
        
        [Url(ErrorMessage = "Please enter a valid URL")]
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
