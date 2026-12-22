using BreakOut.Models;

namespace BreakOut.Game;

public static class LevelFactory
{
    private static readonly LevelDefinition[] Levels =
    [
        new LevelDefinition
        {
            Name = "Love is in the air", SpeedMultiplier = 1.5f, Layout =
            [
                ".111..111.",
                "1222112221",
                "1233223321",
                "1234334321",
                ".12344321.",
                ".12344321.",
                ".12344321.",
                "..123321..",
                "...1221...",
                "....11...."
            ]
        },
        new LevelDefinition
        {
            Name = "Nostalgia", SpeedMultiplier = 1.8f, Layout =
            [
                "5555555555",
                "4444444444",
                "3333333333",
                "2222222222",
                "1111111111"
            ]
        },
        new LevelDefinition
        {
            Name = "Think inside the box", SpeedMultiplier = 1.8f, Layout =
            [
                "----------",
                "-55555555-",
                "-44444444-",
                "-33333333-",
                "-22222222-",
                "-11111111-",
                "-........-",
                "-........-",
                "-........-",
                "----..----"
            ]
        },
    ];

    public static int LevelCount => Levels.Length;

    public static LevelDefinition GetLevel(int i)
    {
        i = Math.Clamp(i, 0, Levels.Length - 1);
        return Levels[i];
    }
}