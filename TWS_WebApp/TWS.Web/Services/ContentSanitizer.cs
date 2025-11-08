using Ganss.Xss;
using TWS.Web.Models;

namespace TWS.Web.Services
{
    public class ContentSanitizer : IContentSanitizer
    {
        private readonly HtmlSanitizer _htmlSanitizer;

        public ContentSanitizer()
        {
            _htmlSanitizer = new HtmlSanitizer();
        }

        public string Sanitize(string content, ContentType contentType)
        {
            if (string.IsNullOrEmpty(content))
                return string.Empty;

            return contentType switch
            {
                ContentType.PlainText => StripAllHtml(content),
                ContentType.RichText => SanitizeRichText(content),
                ContentType.List => SanitizeList(content),
                ContentType.ImageUrl => content.Trim(),
                _ => content
            };
        }

        public bool Validate(string content, ContentType contentType, int maxLength, out List<string> errors)
        {
            errors = new List<string>();

            if (string.IsNullOrEmpty(content))
            {
                errors.Add("Content cannot be empty.");
                return false;
            }

            if (content.Length > maxLength)
            {
                errors.Add($"Content exceeds maximum length of {maxLength} characters.");
            }

            if (contentType == ContentType.ImageUrl)
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(content, @"^(https?://|/).*\.(jpg|jpeg|png|gif|webp)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                {
                    errors.Add("Invalid image URL format. Must end with .jpg, .jpeg, .png, .gif, or .webp");
                }
            }

            return errors.Count == 0;
        }

        private string StripAllHtml(string content)
        {
            return System.Text.RegularExpressions.Regex.Replace(content, "<.*?>", string.Empty);
        }

        private string SanitizeRichText(string content)
        {
            _htmlSanitizer.AllowedTags.Clear();
            _htmlSanitizer.AllowedTags.Add("p");
            _htmlSanitizer.AllowedTags.Add("strong");
            _htmlSanitizer.AllowedTags.Add("em");
            _htmlSanitizer.AllowedTags.Add("br");
            return _htmlSanitizer.Sanitize(content);
        }

        private string SanitizeList(string content)
        {
            _htmlSanitizer.AllowedTags.Clear();
            _htmlSanitizer.AllowedTags.Add("ul");
            _htmlSanitizer.AllowedTags.Add("ol");
            _htmlSanitizer.AllowedTags.Add("li");
            return _htmlSanitizer.Sanitize(content);
        }
    }
}
