namespace Taskify.Web.Models;

public class MenuItem
{
    public required string Icon { get; set; }
    public required string Text { get; set; }
    public required string Link { get; set; }
    public bool IsActive { get; set; } = false;
}