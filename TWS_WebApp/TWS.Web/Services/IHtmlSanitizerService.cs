namespace TWS.Web.Services
{
    public interface IHtmlSanitizerService
    {
        string Sanitize(string html);
    }
}