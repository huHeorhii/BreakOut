namespace BreakOut.Models;

public class GameSettings
{
    public int Version { get; set; }
    public Difficulty Difficulty { get; set; } = Difficulty.Normal;
    public AppTheme Theme { get; set; }
    public RegisteredColors PaddleColour { get; set; }
    public string? PaddleImageFile { get; set; }

    public bool VibrationEnabled { get; set; }
}