using ReactorForge.DSL;

namespace Api.Forge.Properties;

/// <summary>
/// ItemsLayout is a vertical grid with span 2. The items path is rows. One and Two share the first line. Three is alone on the next line.
/// </summary>
internal static class ItemsLayout
{
    internal const string Version = "properties-items-layout";

    internal const string Title = "Items layout";

    internal const string Note = "ItemsLayout is a vertical grid with span 2. The items path is rows. One and Two share the first line. Three is alone on the next line.";

    internal const string Dsl = """
        ForgeDsl
            .CollectionView(
                "rows",
                ForgeDsl.Label("title").FontSize(22))
            .ItemsLayout(new VerticalGridItemsLayout(2));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/properties/items-layout")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/items-layout", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetPropertiesItemsLayout");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .CollectionView("rows", PropertyView.Row())
            .ItemsLayout(new VerticalGridItemsLayout(2))
            .HeightRequest(180)
            .BackgroundColor(ExampleViews.Paper);
    }
}
