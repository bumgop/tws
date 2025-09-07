using System;
using System.Collections.Generic;

namespace TWS.Web.Models
{
    public class Story
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime PublishDate { get; set; }
        public string Synopsis { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        //public string AudioUrl { get; set; } = string.Empty;
        //public string FullText { get; set; } = string.Empty;
        public ICollection<Theme> Themes { get; set; } = new List<Theme>();
        public ICollection<Broadcast> Broadcasts { get; set; } = new List<Broadcast>();
    }

    public class Theme
    {
        public int ThemeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Story> Stories { get; set; } = new List<Story>();
    }

    public class Broadcast
    {
        public int BroadcastId { get; set; }
        public DateTime BroadcastDate { get; set; }
        public bool IsRepeat { get; set; }
        public int StoryId { get; set; }
        public Story Story { get; set; }

    }
}
