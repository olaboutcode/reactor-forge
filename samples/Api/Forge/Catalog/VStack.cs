using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// Spacing puts each child on its own row. SafeAreaEdges is Container.
/// </summary>
internal static class VStack
{
    internal const string Version = "catalog-v-stack";

    internal const string Title = "Vertical stack";

    internal const string Note = "Spacing puts each child on its own row. SafeAreaEdges is Container.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .Label(ForgeDsl.Lit("Vertical"))
                    .FontSize(22)
                    .TextColor("#1C1C1E"),
                ForgeDsl
                    .Label(ForgeDsl.Lit("Spacing puts each child on its own row."))
                    .FontSize(16)
                    .TextColor("#8E8E93"),
                ForgeDsl
                    .Label(ForgeDsl.Lit("SafeAreaEdges is Container."))
                    .FontSize(16)
                    .TextColor("#8E8E93"),
                ForgeDsl
                    .HStack(
                        ForgeDsl
                            .VStack(
                                ForgeDsl
                                    .BoxView()
                                    .Color("#512BD4")
                                    .HeightRequest(64)
                                    .WidthRequest(64)
                                    .CornerRadius(12),
                                ForgeDsl
                                    .Label(ForgeDsl.Lit("One"))
                                    .FontSize(12)
                                    .TextColor("#1C1C1E")
                                    .HorizontalTextAlignment(TextAlignment.Center))
                            .Spacing(8)
                            .HorizontalOptions(LayoutOptions.Center),
                        ForgeDsl
                            .VStack(
                                ForgeDsl
                                    .BoxView()
                                    .Color("#D600AA")
                                    .HeightRequest(64)
                                    .WidthRequest(64)
                                    .CornerRadius(12),
                                ForgeDsl
                                    .Label(ForgeDsl.Lit("Two"))
                                    .FontSize(12)
                                    .TextColor("#1C1C1E")
                                    .HorizontalTextAlignment(TextAlignment.Center))
                            .Spacing(8)
                            .HorizontalOptions(LayoutOptions.Center),
                        ForgeDsl
                            .VStack(
                                ForgeDsl
                                    .BoxView()
                                    .Color("#2B0B98")
                                    .HeightRequest(64)
                                    .WidthRequest(64)
                                    .CornerRadius(12),
                                ForgeDsl
                                    .Label(ForgeDsl.Lit("Three"))
                                    .FontSize(12)
                                    .TextColor("#1C1C1E")
                                    .HorizontalTextAlignment(TextAlignment.Center))
                            .Spacing(8)
                            .HorizontalOptions(LayoutOptions.Center))
                    .Spacing(16))
            .Spacing(16)
            .Padding(24)
            .BackgroundColor("#F7F5F2")
            .VStart()
            .SafeAreaEdges(SafeAreaEdges.Container);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/v-stack");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/v-stack", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogVStack");

    private static ComponentNode Body()
    {
        return CatalogViews
            .PaperStack(
                ForgeDsl
                    .Label(ForgeDsl.Lit("Vertical"))
                    .FontSize(22)
                    .TextColor(ExampleViews.Ink),
                ExampleViews.Note("Spacing puts each child on its own row."),
                ExampleViews.Note("SafeAreaEdges is Container."),
                CatalogViews.RowOfTiles())
            .SafeAreaEdges(SafeAreaEdges.Container);
    }
}
