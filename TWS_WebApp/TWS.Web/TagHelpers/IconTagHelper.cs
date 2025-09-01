using Microsoft.AspNetCore.Razor.TagHelpers;

namespace TWS.Web.TagHelpers
{
    [HtmlTargetElement("icon")]
    public class IconTagHelper : TagHelper
    {
        public string Name { get; set; } = "";
        public int Size { get; set; } = 16;
        public string Color { get; set; } = "";
        public string Extras { get; set; } = "";

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "svg";
            output.Attributes.SetAttribute("class", $"bi bi-{Name} {Color} {Extras}");
            output.Attributes.SetAttribute("xmnls", "http://www.w3.org/2000/svg");
            output.Attributes.SetAttribute("width", Size.ToString());
            output.Attributes.SetAttribute("height", Size.ToString());
            output.Attributes.SetAttribute("fill", "currentColor");
            output.Attributes.SetAttribute("viewBox", "0 0 16 16");
            output.Attributes.SetAttribute("aria-hidden", "true");

            output.Content.SetHtmlContent($"<use xlink:href=\"/lib/bootstrap-icons/bootstrap-icons.svg#{Name}\"></use>");
        }
    }
}
