namespace BreakOut.Models;

public class LevelSelectItem
{
    public required int LevelIndex { get; init; }
    public required string LevelName { get; init; }
    public int BestScore { get; init; }
    public bool IsUnlocked { get; init; }
    public bool IsCompleted { get; init; }

    public string BestText => IsCompleted ? $"Best: {BestScore}" : "Best: --";
    public string UnlockedText => IsUnlocked ? "" : "Locked";
    public string CompletedText => IsCompleted ? "Completed" : "...";
    
    public double RowOpacity => IsUnlocked ? 1 : 0.2;
    public bool LockedDisplayed => !IsUnlocked;
}