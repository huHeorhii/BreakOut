namespace BreakOut.Models;

public class LevelDefinition
{
    public required string Name { get; init; }
    public required string[] Layout { get; init; }
    public float SpeedMultiplier { get; init; } = 1f;
}