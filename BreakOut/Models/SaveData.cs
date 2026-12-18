namespace BreakOut.Models;

public class SaveData
{
    public int Version { get; set; } 
    public int HighScore { get; set; }
    public List<LevelProgress> Levels { get; set; } = new();

}