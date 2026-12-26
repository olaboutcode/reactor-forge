using System.Globalization;
using System.Text;

namespace ReactorForge.Document.Internals;

/// <summary>
/// Rules for the per-page bag of local literals.
/// </summary>
internal static class LocalLiterals
{
    internal const int Budget = 4 * 1024;

    internal const string OverBudget = "The local literals are over 4 KB.";

    internal static bool IsIdentifier(string key)
    {
        if (key.Length == 0 || !IsName(key[0], start: true))
        {
            return false;
        }

        for (var index = 1; index < key.Length; index++)
        {
            if (!IsName(key[index], start: false))
            {
                return false;
            }
        }

        return true;
    }

    internal static bool IsType(string kind) => kind is "string" or "number" or "bool";

    internal static string Kind(Literal literal)
    {
        return literal switch
        {
            Text => "string",
            Number => "number",
            Flag => "bool",
            _ => "",
        };
    }

    internal static bool Matches(string kind, Literal literal) =>
        string.Equals(kind, Kind(literal), StringComparison.Ordinal);

    internal static int Size(string key, Literal literal)
    {
        var bytes = Encoding.UTF8.GetByteCount(key);
        bytes += literal switch
        {
            Text text => Encoding.UTF8.GetByteCount(text.Value),
            Number number => Encoding.UTF8.GetByteCount(number.Value.ToString(CultureInfo.InvariantCulture)),
            Flag flag => flag.Value ? 4 : 5,
        };
        return bytes;
    }

    private static bool IsName(char character, bool start) =>
        character == '_' || char.IsLetter(character) || (!start && char.IsDigit(character));
}
