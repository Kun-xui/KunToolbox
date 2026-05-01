namespace KunToolbox.Models;

public class ToolboxConfig
{
    public string Version { get; set; } = "1.0.0";
    public AppSettings Settings { get; set; } = new();
    public List<ToolCategory> Categories { get; set; } = new();
}
