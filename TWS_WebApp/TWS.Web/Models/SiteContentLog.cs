using System.ComponentModel.DataAnnotations;

namespace TWS.Web.Models
{
    public class SiteContentLog
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Page { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string ElementKey { get; set; } = string.Empty;

        [Required]
        public string Action { get; set; } = string.Empty;

        public string? OldContent { get; set; }

        public string? NewContent { get; set; }

        [MaxLength(450)]
        public string? ActorUserId { get; set; }

        [MaxLength(256)]
        public string? ActorUserName { get; set; }

        public DateTime Timestamp { get; set; }

        public int? ProposalId { get; set; }

        public int Version { get; set; }
    }
}
