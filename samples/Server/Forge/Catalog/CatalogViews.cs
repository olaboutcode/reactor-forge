using ReactorForge.DSL;

namespace Server.Forge.Catalog;

/// <summary>
/// Tiles, rows, and fields the catalog examples share.
/// </summary>
internal static class CatalogViews
{
    internal const string PrimaryDark = "#AC99EA";

    internal const string Secondary = "#DFD8F7";

    internal static ComponentNode Mark(string text)
        => ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(ExampleViews.Ink)
            .Padding(16, 12);

    internal static ComponentNode Tile(string color, string caption)
        => ForgeDsl
            .VStack(
                ForgeDsl
                    .BoxView()
                    .Color(color)
                    .HeightRequest(64)
                    .WidthRequest(64)
                    .CornerRadius(12),
                ForgeDsl
                    .Label(ForgeDsl.Lit(caption))
                    .FontSize(12)
                    .TextColor(ExampleViews.Ink)
                    .HorizontalTextAlignment(TextAlignment.Center))
            .Spacing(8)
            .HorizontalOptions(LayoutOptions.Center);

    internal static ComponentNode RowOfTiles()
        => ForgeDsl
            .HStack(
                Tile(ExampleViews.Primary, "One"),
                Tile(ExampleViews.Magenta, "Two"),
                Tile(ExampleViews.Tertiary, "Three"))
            .Spacing(16);

    internal static ComponentNode PaperStack(params ComponentNode[] children)
        => ForgeDsl
            .VStack(children)
            .Spacing(16)
            .Padding(24)
            .BackgroundColor(ExampleViews.Paper)
            .VStart();

    internal static ComponentNode[] Placed()
        =>
        [
            ForgeDsl
                .BoxView()
                .Color(ExampleViews.Primary)
                .HeightRequest(72)
                .WidthRequest(72)
                .CornerRadius(16),
            ForgeDsl
                .BoxView()
                .Color(ExampleViews.Magenta)
                .HeightRequest(56)
                .WidthRequest(56)
                .CornerRadius(16)
                .TranslationX(88)
                .TranslationY(40),
            ForgeDsl
                .BoxView()
                .Color(ExampleViews.Tertiary)
                .HeightRequest(40)
                .WidthRequest(120)
                .CornerRadius(16)
                .TranslationX(160)
                .TranslationY(16),
        ];

    internal static ComponentNode Row()
        => ForgeDsl
            .HStack(
                ForgeDsl
                    .BoxView()
                    .Color(ExampleViews.Primary)
                    .HeightRequest(40)
                    .WidthRequest(40)
                    .CornerRadius(8),
                ForgeDsl
                    .Label(ForgeDsl.Path("title"))
                    .TextColor(ExampleViews.Ink)
                    .FontSize(16)
                    .VerticalOptions(LayoutOptions.Center))
            .Spacing(12)
            .Padding(16)
            .BackgroundColor(ExampleViews.Paper);

    internal static ComponentNode Field(ComponentNode input)
        => ForgeDsl
            .Border(input)
            .Stroke(ExampleViews.Muted)
            .StrokeThickness(1)
            .StrokeCornerRadius(8)
            .Padding(12, 8)
            .Margin(24)
            .BackgroundColor(ExampleViews.White)
            .VStart();
}
