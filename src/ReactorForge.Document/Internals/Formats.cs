using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReactorForge.Document.Internals;

/// <summary>
/// Formats a value in a culture. The style is date, time, number, currency, percent, or count.
/// </summary>
internal static class Formats
{
    internal static void Require(FormatStyle style, int argCount)
    {
        _ = Name(style);
        if (argCount != Expected(style))
        {
            throw new FormatException(Needs(style));
        }
    }

    internal static string Name(FormatStyle style)
    {
        return style switch
        {
            FormatStyle.Date => "date",
            FormatStyle.Time => "time",
            FormatStyle.Number => "number",
            FormatStyle.Currency => "currency",
            FormatStyle.Percent => "percent",
            FormatStyle.Count => "count",
            _ => throw new FormatException($"Unknown format style '{style}'."),
        };
    }

    internal static bool TryRead(string name, out FormatStyle style)
    {
        switch (name)
        {
            case "date":
                style = FormatStyle.Date;
                return true;
            case "time":
                style = FormatStyle.Time;
                return true;
            case "number":
                style = FormatStyle.Number;
                return true;
            case "currency":
                style = FormatStyle.Currency;
                return true;
            case "percent":
                style = FormatStyle.Percent;
                return true;
            case "count":
                style = FormatStyle.Count;
                return true;
            default:
                style = default;
                return false;
        }
    }

    internal static string Apply(FormatStyle style, Literal value, IReadOnlyList<Literal> args, CultureInfo culture) =>
        Apply(style, Piece.From(value), From(args), culture);

    internal static string Apply(string style, JsonNode? value, IReadOnlyList<JsonNode?> args, CultureInfo culture) =>
        TryRead(style, out var known)
            ? Apply(known, Piece.From(value), From(args), culture)
            : throw new FormatException($"Unknown format style '{style}'.");

    private static int Expected(FormatStyle style)
    {
        return style switch
        {
            FormatStyle.Currency => 1,
            FormatStyle.Count => 2,
            _ => 0,
        };
    }

    private static string Needs(FormatStyle style)
    {
        return style switch
        {
            FormatStyle.Currency => "currency takes a value and an ISO code.",
            FormatStyle.Count => "count takes a value, a singular, and a plural.",
            _ => $"{Name(style)} takes a value.",
        };
    }

    private static string Apply(FormatStyle style, Piece value, IReadOnlyList<Piece> args, CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        Require(style, args.Count);
        return style switch
        {
            FormatStyle.Date => Date(value, culture),
            FormatStyle.Time => Time(value, culture),
            FormatStyle.Number => Number(value, culture),
            FormatStyle.Currency => Currency(value, args, culture),
            FormatStyle.Percent => Percent(value, culture),
            FormatStyle.Count => Count(value, args),
            _ => throw new FormatException($"Unknown format style '{style}'."),
        };
    }

    private static string Date(Piece value, CultureInfo culture)
    {
        return Clock(value, culture, out var moment)
            ? moment.ToString("d", culture)
            : throw new FormatException("date needs a date.");
    }

    private static string Time(Piece value, CultureInfo culture)
    {
        return Clock(value, culture, out var moment)
            ? moment.ToString("t", culture)
            : throw new FormatException("time needs a time.");
    }

    private static bool Clock(Piece value, CultureInfo culture, out DateTime moment)
    {
        if (value.Text is { Length: > 0 } text
            && (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out moment)
                || DateTime.TryParse(text, culture, DateTimeStyles.None, out moment)))
        {
            return true;
        }

        moment = default;
        return false;
    }

    private static string Number(Piece value, CultureInfo culture)
    {
        return value.IsNumber
            ? value.Amount.ToString("N", culture)
            : throw new FormatException("number needs a number.");
    }

    private static string Currency(Piece value, IReadOnlyList<Piece> args, CultureInfo culture)
    {
        if (!value.IsNumber)
        {
            throw new FormatException("currency needs a number.");
        }

        if (args[0].Text is not { } text || !Iso(text, out var code))
        {
            throw new FormatException("currency needs an ISO code.");
        }

        // The culture's currency pattern places the ISO code.
        var format = (NumberFormatInfo)culture.NumberFormat.Clone();
        format.CurrencySymbol = code;
        return value.Amount.ToString("C", format);
    }

    private static string Percent(Piece value, CultureInfo culture)
    {
        return value.IsNumber
            ? value.Amount.ToString("P", culture)
            : throw new FormatException("percent needs a number.");
    }

    private static string Count(Piece value, IReadOnlyList<Piece> args)
    {
        return !value.IsNumber
            ? throw new FormatException("count needs a number.")
            : args[0].Text is { } singular && args[1].Text is { } plural
                ? value.Amount == 1 ? singular : plural
                : throw new FormatException("count needs a singular and a plural.");
    }

    private static bool Iso(string text, out string code)
    {
        code = text.Trim();
        if (code.Length != 3)
        {
            return false;
        }

        foreach (var letter in code)
        {
            if (!char.IsAsciiLetter(letter))
            {
                return false;
            }
        }

        return true;
    }

    private static Piece[] From(IReadOnlyList<Literal> args)
    {
        var pieces = new Piece[args.Count];
        for (var index = 0; index < args.Count; index++)
        {
            pieces[index] = Piece.From(args[index]);
        }

        return pieces;
    }

    private static Piece[] From(IReadOnlyList<JsonNode?> args)
    {
        var pieces = new Piece[args.Count];
        for (var index = 0; index < args.Count; index++)
        {
            pieces[index] = Piece.From(args[index]);
        }

        return pieces;
    }

    private sealed class Piece
    {
        private Piece(bool number, double amount, string? text)
        {
            IsNumber = number;
            Amount = amount;
            Text = text;
        }

        public bool IsNumber { get; }

        public double Amount { get; }

        public string? Text { get; }

        public static Piece From(Literal literal)
        {
            Piece piece = new(number: false, amount: 0, text: null);
            switch (literal)
            {
                case Number number:
                    piece = new Piece(number: true, amount: number.Value, text: null);
                    break;
                case Text text:
                    piece = new Piece(number: false, amount: 0, text: text.Value);
                    break;
            }

            return piece;
        }

        public static Piece From(JsonNode? node)
        {
            if (node is not JsonValue json)
            {
                return new Piece(number: false, amount: 0, text: null);
            }

            var kind = json.GetValueKind();
            if (kind is JsonValueKind.Number)
            {
                if (json.TryGetValue(out double amount))
                {
                    return new Piece(number: true, amount: amount, text: null);
                }

                if (json.TryGetValue(out int whole))
                {
                    return new Piece(number: true, amount: whole, text: null);
                }
            }

            return kind is JsonValueKind.String && json.TryGetValue(out string? text) && text is not null
                ? new Piece(number: false, amount: 0, text: text)
                : new Piece(number: false, amount: 0, text: null);
        }
    }
}
