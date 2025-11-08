using Microsoft.AspNetCore.Razor.TagHelpers;
using TWS.Web.Services;

namespace TWS.Web.TagHelpers
{
    [HtmlTargetElement("editable-content")]
    public class EditableContentTagHelper : TagHelper
    {
        private readonly ISiteContentService _contentService;

        public EditableContentTagHelper(ISiteContentService contentService)
        {
            _contentService = contentService;
        }

        [HtmlAttributeName("page")]
        public string Page { get; set; } = string.Empty;

        [HtmlAttributeName("key")]
        public string Key { get; set; } = string.Empty;

        [HtmlAttributeName("tag")]
        public string Tag { get; set; } = "span";

        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var content = await _contentService.GetContentAsync(Page, Key);
            
            output.TagName = Tag;
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("data-editable-page", Page);
            output.Attributes.SetAttribute("data-editable-key", Key);
            output.Content.SetHtmlContent(string.IsNullOrEmpty(content) ? $"[{Page}:{Key}]" : content);
        }
    }
}
