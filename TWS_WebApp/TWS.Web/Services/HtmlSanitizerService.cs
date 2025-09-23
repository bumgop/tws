using System.Text.RegularExpressions;

namespace TWS.Web.Services
{
    public class HtmlSanitizerService : IHtmlSanitizerService
    {
        private static readonly HashSet<string> AllowedTags = new(StringComparer.OrdinalIgnoreCase)
        {
            "p", "br", "strong", "b", "em", "i", "u", "h1", "h2", "h3", "h4", "h5", "h6",
            "ul", "ol", "li", "blockquote", "a", "img", "span", "div"
        };

        private static readonly HashSet<string> AllowedAttributes = new(StringComparer.OrdinalIgnoreCase)
        {
            "href", "src", "alt", "title", "class"
        };

        public string Sanitize(string html)
        {
            if (string.IsNullOrEmpty(html))
                return string.Empty;

            // Remove script tags and their content
            html = Regex.Replace(html, @"<script[^>]*>.*?</script>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            
            // Remove dangerous event handlers
            html = Regex.Replace(html, @"\s*on\w+\s*=\s*[""'][^""']*[""']", "", RegexOptions.IgnoreCase);
            
            // Remove javascript: protocols
            html = Regex.Replace(html, @"javascript\s*:", "", RegexOptions.IgnoreCase);
            
            // Remove data: protocols except for images
            html = Regex.Replace(html, @"(?<!src\s*=\s*[""'])data\s*:", "", RegexOptions.IgnoreCase);
            
            // Remove style attributes that could contain expressions
            html = Regex.Replace(html, @"\s*style\s*=\s*[""'][^""']*[""']", "", RegexOptions.IgnoreCase);

            return html;
        }
    }
}