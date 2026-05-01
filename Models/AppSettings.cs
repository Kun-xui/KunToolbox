namespace KunToolbox.Models;

public class AppSettings
{
    /// <summary>
    /// Ask / Copy / Reference
    /// </summary>
    public string DefaultAddMode { get; set; } = "Ask";

    public bool EnableBackground { get; set; } = true;
    public string BackgroundPath { get; set; } = "Assets/Backgrounds/default_background.png";

    /// <summary>
    /// 0-1. 越大面板越不透明。
    /// </summary>
    public double PanelOpacity { get; set; } = 0.82;
}
