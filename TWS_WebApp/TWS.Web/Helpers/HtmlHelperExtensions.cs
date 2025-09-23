using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using TWS.Web.Services;

namespace TWS.Web.Helpers
{
    public static class HtmlHelperExtensions
    {
        public static IHtmlContent SanitizedRaw(this IHtmlHelper htmlHelper, string html)
        {
            var sanitizer = htmlHelper.ViewContext.HttpContext.RequestServices.GetRequiredService<IHtmlSanitizerService>();
            var sanitizedHtml = sanitizer.Sanitize(html);
            return new HtmlString(sanitizedHtml);
        }
    }
}