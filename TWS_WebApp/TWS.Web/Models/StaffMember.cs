namespace TWS.Web.Models;

public class StaffMember
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Biography { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = "https://placehold.co/300x300";
    public int DisplayOrder { get; set; }
}
