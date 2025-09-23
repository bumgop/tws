using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TWS.Web.Models
{
    public class Story
    {
        // Story properties
        public int Id { get; set; }
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        public DateTime PublishDate { get; set; }
        public string Synopsis { get; set; } = string.Empty;

        // Related assets
        public string ImageUrl { get; set; } = string.Empty;
        public string? AudioUrl { get; set; } = string.Empty;
        public string? FullText { get; set; } = string.Empty;

        // Series support
        public int? SeriesId { get; set; }
        public Series? Series { get; set; }
        public int? SeriesOrder { get; set; }
        public bool IsSeriesFinale { get; set; }

        // Relationships
        public ICollection<Theme> Themes { get; set; } = new List<Theme>();
        public ICollection<Broadcast> Broadcasts { get; set; } = new List<Broadcast>();
    }

    public enum ThemeType
    {
        General = 0,
        TimePeriod = 1,
        Character = 2
    }

    public class Theme
    {

        public int ThemeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ThemeType Type { get; set; } = ThemeType.General;
        public ICollection<Story> Stories { get; set; } = new List<Story>();
    }

    public class Broadcast
    {
        public int BroadcastId { get; set; }
        public DateTime BroadcastDate { get; set; }
        public bool IsRepeat { get; set; }
        public int StoryId { get; set; }
        public Story Story { get; set; } = null!;

    }

    public class Series
    {
        public int SeriesId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ICollection<Story> Stories { get; set; } = new List<Story>();
    }
}
