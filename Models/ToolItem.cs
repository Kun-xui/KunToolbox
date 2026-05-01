namespace KunToolbox.Models;

public class ToolItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string Type { get; set; } = "exe"; // exe / url / image
    public string Path { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Description { get; set; } = "";
    public string AddedDate { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
    public bool Hidden { get; set; } = false;
}
