using System.ComponentModel.DataAnnotations;

namespace TWS.Web.Models
{
    public class ProposedSiteEdit
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Page { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string ElementKey { get; set; } = string.Empty;

        [Required]
        public string ProposedContent { get; set; } = string.Empty;

        [Required, MaxLength(450)]
        public string SubmittedBy { get; set; } = string.Empty;

        [MaxLength(256)]
        public string? SubmittedByName { get; set; }

        public DateTime SubmittedAt { get; set; }

        [Required]
        public ProposalStatus Status { get; set; }

        [MaxLength(450)]
        public string? ReviewedBy { get; set; }

        [MaxLength(256)]
        public string? ReviewedByName { get; set; }

        public DateTime? ReviewedAt { get; set; }

        [MaxLength(1000)]
        public string? ReviewNotes { get; set; }

        public int SiteContentId { get; set; }
        public SiteContent? SiteContent { get; set; }
    }

    public enum ProposalStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }
}
