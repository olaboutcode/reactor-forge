using ReactorForge.DSL;

namespace Server.Forge;

/// <summary>
/// The labels, buttons, and fields the examples share.
/// </summary>
internal static class ExampleViews
{
    internal const string Ink = "#1C1C1E";

    internal const string Muted = "#8E8E93";

    internal const string Primary = "#512BD4";

    internal const string Paper = "#F7F5F2";

    internal const string Tertiary = "#2B0B98";

    internal const string Magenta = "#D600AA";

    internal const string White = "#FFFFFF";

    internal const string CodeFont = "JetBrains Mono";

    internal static ComponentNode Stack(params ComponentNode[] children)
        => ForgeDsl
            .VStack(children)
            .Spacing(16)
            .Padding(16)
            .VStart();

    internal static ComponentNode Note(string text)
        => ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Muted);

    internal static ComponentNode Code(string dsl, string app)
        => ForgeDsl
            .VStack(
                Caption("DSL"),
                Block(dsl),
                Caption("App"),
                Block(app))
            .Spacing(8)
            .HFill();

    internal static ComponentNode Code(string dsl, string app, string data)
        => ForgeDsl
            .VStack(
                Caption("DSL"),
                Block(dsl),
                Caption("Data"),
                Block(data),
                Caption("App"),
                Block(app))
            .Spacing(8)
            .HFill();

    private static ComponentNode Caption(string text)
        => ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(13)
            .TextColor(Muted);

    private static ComponentNode Block(string text)
        => ForgeDsl
            .Border(
                ForgeDsl
                .HScrollView(Lines(text))
                .Padding(0, 12)
            )
            .BackgroundColor(Paper)
            .Padding(12)
            .Stroke(Muted)
            .StrokeThickness(1)
            .StrokeCornerRadius(8)
            .HFill();

    private static ComponentNode Lines(string text)
    {
        var rows = text.Replace("\r\n", "\n", StringComparison.Ordinal).TrimEnd('\n').Split('\n');
        var lines = new ComponentNode[rows.Length];
        for (var index = 0; index < rows.Length; index++)
        {
            var line = rows[index];
            lines[index] = ForgeDsl
                .Label(ForgeDsl.Lit(line.Length == 0 ? " " : line))
                .FontFamily(CodeFont)
                .FontSize(12)
                .TextColor(Ink)
                .LineBreakMode(LineBreakMode.NoWrap);
        }

        return ForgeDsl.VStack(lines).Spacing(0);
    }

    internal static ComponentNode Heading(string text)
        => ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Ink);

    internal static ComponentNode Value(string path)
        => ForgeDsl
            .Label(ForgeDsl.Path(path))
            .FontSize(22)
            .TextColor(Ink);

    internal static ComponentNode Literal(string text)
        => ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(22)
            .TextColor(Ink);

    internal static ComponentNode Button(string caption)
        => ForgeDsl
            .Button(ForgeDsl.Lit(caption))
            .TextColor(White)
            .BackgroundColor(Primary)
            .MinimumHeightRequest(44)
            .CornerRadius(12);

    internal static ComponentNode Field(ComponentNode input)
        => ForgeDsl
            .Border(input)
            .Stroke(Muted)
            .StrokeThickness(1)
            .StrokeCornerRadius(8)
            .Padding(12, 8)
            .BackgroundColor(White)
            .VStart();
}
