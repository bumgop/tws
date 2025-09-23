using System.ComponentModel.DataAnnotations;

namespace TWS.Web.Models
{
    public class ScheduledBroadcast
    {
        public int Id { get; set; }
        
        [Required]
        public int StoryId { get; set; }
        public Story Story { get; set; } = null!;
        
        [Required]
        public DateTime ScheduledDateTime { get; set; }
        
        public bool IsRepeat { get; set; }
        
        [StringLength(200)]
        public string? EmailSubject { get; set; }
        
        public string? EmailBody { get; set; }
        
        public bool IsPublished { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}