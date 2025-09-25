using TWS.Web.Services;
using Xunit;

namespace TWS.Web.Tests.Services
{
    public class HtmlSanitizerServiceTests
    {
        private readonly HtmlSanitizerService _sanitizer = new();

        [Fact]
        public void Sanitize_RemovesScriptTags()
        {
            var input = "<p>Hello</p><script>alert('xss')</script>";
            var result = _sanitizer.Sanitize(input);
            Assert.DoesNotContain("<script>", result);
            Assert.Contains("<p>Hello</p>", result);
        }

        [Fact]
        public void Sanitize_RemovesEventHandlers()
        {
            var input = "<div onclick='alert(1)'>Click me</div>";
            var result = _sanitizer.Sanitize(input);
            Assert.DoesNotContain("onclick", result);
            Assert.Contains("<div>Click me</div>", result);
        }

        [Fact]
        public void Sanitize_RemovesJavaScriptProtocol()
        {
            var input = "<a href='javascript:alert(1)'>Link</a>";
            var result = _sanitizer.Sanitize(input);
            Assert.DoesNotContain("javascript:", result);
        }

        [Fact]
        public void Sanitize_PreservesSafeHtml()
        {
            var input = "<p><strong>Bold</strong> and <em>italic</em> text</p>";
            var result = _sanitizer.Sanitize(input);
            Assert.Equal(input, result);
        }

        [Fact]
        public void Sanitize_HandlesNullAndEmpty()
        {
            Assert.Equal(string.Empty, _sanitizer.Sanitize(null!));
            Assert.Equal(string.Empty, _sanitizer.Sanitize(""));
        }

        [Fact]
        public void Sanitize_RemovesDataProtocols()
        {
            var input = "<a href='data:text/html,<script>alert(1)</script>'>Link</a>";
            var result = _sanitizer.Sanitize(input);
            Assert.DoesNotContain("data:", result);
        }

        [Fact]
        public void Sanitize_RemovesStyleAttributes()
        {
            var input = "<div style='background:url(javascript:alert(1))'>Content</div>";
            var result = _sanitizer.Sanitize(input);
            Assert.DoesNotContain("style=", result);
        }

        [Fact]
        public void Sanitize_PreservesAllowedContent()
        {
            var input = "<p>Safe <strong>content</strong> with <a href='https://example.com'>link</a></p>";
            var result = _sanitizer.Sanitize(input);
            Assert.Contains("<p>", result);
            Assert.Contains("<strong>", result);
            Assert.Contains("https://example.com", result);
        }
    }
}