using ReactorForge.DSL.Semantics;

namespace ReactorForge.DSL.Internals;

/// <summary>
/// Wire names for <see cref="HeadingLevel"/>.
/// </summary>
internal static class HeadingNames
{
    internal static bool TryParse(string text, out int level)
    {
        level = text switch
        {
            "none" => 0,
            "level1" => 1,
            "level2" => 2,
            "level3" => 3,
            "level4" => 4,
            "level5" => 5,
            "level6" => 6,
            _ => -1,
        };
        return level >= 0;
    }

    internal static string Name(HeadingLevel level)
    {
        var name = level switch
        {
            HeadingLevel.None => "none",
            HeadingLevel.Level1 => "level1",
            HeadingLevel.Level2 => "level2",
            HeadingLevel.Level3 => "level3",
            HeadingLevel.Level4 => "level4",
            HeadingLevel.Level5 => "level5",
            HeadingLevel.Level6 => "level6",
            _ => null,
        };
        return name ?? throw new ArgumentOutOfRangeException(nameof(level));
    }
}
