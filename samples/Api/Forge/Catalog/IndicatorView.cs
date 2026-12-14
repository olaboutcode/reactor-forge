using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// IndicatorTemplate is a box. Count is 4, so the view draws four boxes. CornerRadius on each box is 8, 0, 8, 0, so the left corners are round and the right corners are square. On iOS the view does not show. That is a MAUI issue. Open indicator under Custom.
/// </summary>
internal static class IndicatorView
{
    internal const string Version = "catalog-indicator-view";

    internal const string Title = "Indicator view";

    internal const string Note = "IndicatorTemplate is a box. Count is 4, so the view draws four boxes. CornerRadius on each box is 8, 0, 8, 0, so the left corners are round and the right corners are square. On iOS the view does not show. That is a MAUI issue. Open indicator under Custom.";

    internal const string Dsl = """
        ForgeDsl
            .IndicatorView()
            .Count(4)
            .IndicatorTemplate(
                ForgeDsl
                    .BoxView()
                    .Color("#512BD4")
                    .WidthRequest(12)
                    .HeightRequest(12)
                    .CornerRadius(8, 0, 8, 0))
            .HeightRequest(40)
            .Margin(24)
            .HStart()
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/indicator-view");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/indicator-view", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogIndicatorView");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .IndicatorView()
            .Count(4)
            .IndicatorTemplate(ForgeDsl
                .BoxView()
                .Color(ExampleViews.Primary)
                .WidthRequest(12)
                .HeightRequest(12)
                .CornerRadius(8, 0, 8, 0))
            .HeightRequest(40)
            .Margin(24)
            .HStart()
            .VStart();
    }
}
