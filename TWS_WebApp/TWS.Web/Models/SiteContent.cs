using System.ComponentModel.DataAnnotations;

namespace TWS.Web.Models
{
    public class SiteContent
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Page { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string ElementKey { get; set; } = string.Empty;

        [Required]
        public ContentType ContentType { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        public int MaxLength { get; set; }

        public DateTime LastModified { get; set; }

        [MaxLength(450)]
        public string? ModifiedBy { get; set; }

        public int Version { get; set; }
    }

    public enum ContentType
    {
        PlainText = 0,
        RichText = 1,
        List = 2,
        ImageUrl = 3
    }
}
