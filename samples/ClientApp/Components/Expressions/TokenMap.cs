using ReactorForge;

namespace ClientApp.Components.Expressions;

/// <summary>
/// The literals a token name resolves to. Light and Dark are two maps for one document.
/// </summary>
internal static class TokenMap
{
    private static ForgeBuilder? _forge;

    internal static void Use(ForgeBuilder forge)
    {
        ArgumentNullException.ThrowIfNull(forge);
        _forge = forge;
        Apply(dark: false);
    }

    internal static void Apply(bool dark) => _forge?.ConfigureTokens(dict => Copy(dict, dark ? Dark : Light));

    private static Dictionary<string, string> Copy(Dictionary<string, string> dict, Dictionary<string, string> source)
    {
        foreach (var pair in source)
        {
            dict[pair.Key] = pair.Value;
        }

        return dict;
    }

    private static Dictionary<string, string> Light { get; } = new(StringComparer.Ordinal)
    {
        ["color.ink"] = "#1C1C1E",
        ["color.card"] = "#F7F5F2",
        ["type.body"] = "17",
        ["radius.card"] = "12",
    };

    private static Dictionary<string, string> Dark { get; } = new(StringComparer.Ordinal)
    {
        ["color.ink"] = "#FFFFFF",
        ["color.card"] = "#2C2C2E",
        ["type.body"] = "22",
        ["radius.card"] = "28",
    };
}
