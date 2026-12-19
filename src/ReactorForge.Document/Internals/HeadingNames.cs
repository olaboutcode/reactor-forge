namespace ReactorForge.Document.Internals;

/// <summary>
/// Wire names for a heading level. The document stores none, level1, level2, level3, level4, level5, or level6.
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

    internal static string Name(int level)
    {
        var name = level switch
        {
            0 => "none",
            1 => "level1",
            2 => "level2",
            3 => "level3",
            4 => "level4",
            5 => "level5",
            6 => "level6",
            _ => null,
        };
        return name ?? throw new ArgumentOutOfRangeException(nameof(level));
    }
}
