namespace TWS.Web.Models;

public class Testimonial
{
    public int Id { get; set; }
    public string Quote { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}
