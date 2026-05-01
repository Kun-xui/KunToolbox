namespace KunToolbox.Models;

public class ToolCategory
{
    public string Name { get; set; } = "";
    public List<ToolItem> Items { get; set; } = new();
}
