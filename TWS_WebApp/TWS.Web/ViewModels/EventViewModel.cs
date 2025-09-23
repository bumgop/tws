using System;
using System.Collections.Generic;

namespace TWS.Web.ViewModels
{
    public class EventViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Subtitle { get; set; } = "";
        public DateTime Date { get; set; }
        public string Location { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public string Description { get; set; } = "";
        public string Agenda { get; set; } = "";
        public string Speakers { get; set; } = "";
        public string RegistrationUrl { get; set; } = "#";
        public List<EventViewModel> RelatedEvents { get; set; } = new();
    }
}
