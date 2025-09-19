using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TWS.Web.Models;

namespace TWS.Web.Areas.Admin.ViewModels
{
    public class ScheduleBroadcastViewModel
    {
        [Required]
        public int StoryId { get; set; }
        public List<SelectListItem> AvailableStories { get; set; } = new();

        [Required]
        [DataType(DataType.Date)]
        public DateTime BroadcastDate { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan BroadcastTime { get; set; }

        public bool IsRepeat {  get; set; }

        [StringLength(200)]
        public string? EmailSubject { get; set; } = string.Empty;

        public string? EmailBody { get; set; } = string.Empty;
    }
}
