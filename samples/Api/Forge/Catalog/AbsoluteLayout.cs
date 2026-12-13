using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// Three boxes sit on the layout by TranslationX and TranslationY. The layout is 180 tall.
/// </summary>
internal static class AbsoluteLayout
{
    internal const string Version = "catalog-absolute-layout";

    internal const string Title = "Absolute layout";

    internal const string Note = "Three boxes sit on the layout by TranslationX and TranslationY. The layout is 180 tall.";

    internal const string Dsl = """
        ForgeDsl
            .AbsoluteLayout(
                ForgeDsl
                    .BoxView()
                    .Color("#512BD4")
                    .HeightRequest(72)
                    .WidthRequest(72)
                    .CornerRadius(16),
                ForgeDsl
                    .BoxView()
                    .Color("#D600AA")
                    .HeightRequest(56)
                    .WidthRequest(56)
                    .CornerRadius(16)
                    .TranslationX(88)
                    .TranslationY(40),
                ForgeDsl
                    .BoxView()
                    .Color("#2B0B98")
                    .HeightRequest(40)
                    .WidthRequest(120)
                    .CornerRadius(16)
                    .TranslationX(160)
                    .TranslationY(16))
            .HeightRequest(180)
            .Margin(24)
            .BackgroundColor("#F7F5F2")
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/absolute-layout");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/absolute-layout", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogAbsoluteLayout");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .AbsoluteLayout(CatalogViews.Placed())
            .HeightRequest(180)
            .Margin(24)
            .BackgroundColor(ExampleViews.Paper)
            .VStart();
    }
}
