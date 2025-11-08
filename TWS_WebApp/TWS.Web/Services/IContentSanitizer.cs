using TWS.Web.Models;

namespace TWS.Web.Services
{
    public interface IContentSanitizer
    {
        string Sanitize(string content, ContentType contentType);
        bool Validate(string content, ContentType contentType, int maxLength, out List<string> errors);
    }
}
