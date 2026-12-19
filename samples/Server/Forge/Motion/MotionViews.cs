using ReactorForge.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// The views the motion examples animate.
/// </summary>
internal static class MotionViews
{
    internal const string Ink = "#1C1C1E";

    internal const string Muted = "#8E8E93";

    internal const string Paper = "#F7F5F2";

    internal const string Primary = "#512BD4";

    internal const string Magenta = "#D600AA";

    internal const string White = "#FFFFFF";

    internal const uint Duration = 900;

    internal static ComponentNode Title(string text) =>
        ForgeDsl.Label(ForgeDsl.Lit(text)).FontSize(22).TextColor(Ink);

    internal static ComponentNode Text(Expr value) =>
        ForgeDsl.Label(value).FontSize(22).TextColor(Ink);

    internal static ComponentNode Note(string text) =>
        ForgeDsl.Label(ForgeDsl.Lit(text)).FontSize(16).TextColor(Muted);

    internal static ComponentNode Caption(string text) =>
        ForgeDsl.Label(ForgeDsl.Lit(text)).FontSize(16).TextColor(White).BackgroundColor(Primary).Padding(8).HStart();

    internal static ComponentNode Square(string color, double size = 72) =>
        ForgeDsl.BoxView().Color(color).WidthRequest(size).HeightRequest(size).CornerRadius(8).HStart();

    internal static ComponentNode Paint(string color) =>
        ForgeDsl.BoxView().Color("Transparent").BackgroundColor(color).WidthRequest(88).HeightRequest(88).CornerRadius(8).HStart();

    internal static ComponentNode Card() =>
        ForgeDsl.BoxView().Color(Primary).WidthRequest(120).HeightRequest(72).CornerRadius(8).HStart();

    internal static ComponentNode Dot() =>
        ForgeDsl.BoxView().Color(Magenta).WidthRequest(20).HeightRequest(20).CornerRadius(10).HStart().VStart();

    internal static ComponentNode Stage(ComponentNode child) =>
        ForgeDsl.Border(child).BackgroundColor(Paper).Padding(16).StrokeThickness(0).HeightRequest(220).HFill();
}
