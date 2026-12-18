namespace ReactorForge.Internals;

/// <summary>
/// The app's token map. Render reads it. Parse does not.
/// </summary>
internal static class Tokens
{
    private static Dictionary<string, string> Map = [with(StringComparer.Ordinal)];

    internal static void Replace(IReadOnlyDictionary<string, string> tokens)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        var next = new Dictionary<string, string>(tokens.Count, StringComparer.Ordinal);
        foreach (var pair in tokens)
        {
            if (string.IsNullOrEmpty(pair.Key))
            {
                throw new ArgumentException("A token needs a name.", nameof(tokens));
            }

            next.Add(pair.Key, pair.Value);
        }

        Map = next;
    }

    internal static void Clear() => Map = [with(StringComparer.Ordinal)];

    internal static string Resolve(string name)
    {
        return Map.TryGetValue(name, out var literal)
            ? literal
            : throw new FormatException($"Unknown token '{name}'.");
    }
}
