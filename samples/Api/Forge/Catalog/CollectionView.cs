using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// Items are rows. Header is Rows and footer is End. ItemsLayout is a vertical grid with span 2. The data document sets rows to One through Four.
/// </summary>
internal static class CollectionView
{
    internal const string Version = "catalog-collection-view";

    internal const string Title = "Collection view";

    internal const string Note = "Items are rows. Header is Rows and footer is End. ItemsLayout is a vertical grid with span 2. The data document sets rows to One through Four.";

    internal const string Dsl = """
        ForgeDsl
            .CollectionView(
                "rows",
                ForgeDsl
                    .HStack(
                        ForgeDsl
                            .BoxView()
                            .Color("#512BD4")
                            .HeightRequest(40)
                            .WidthRequest(40)
                            .CornerRadius(8),
                        ForgeDsl
                            .Label("title")
                            .TextColor("#1C1C1E")
                            .FontSize(16)
                            .VerticalOptions(LayoutOptions.Center))
                    .Spacing(12)
                    .Padding(16)
                    .BackgroundColor("#F7F5F2"))
            .Header(
                ForgeDsl
                    .Label(ForgeDsl.Lit("Rows"))
                    .FontSize(16)
                    .TextColor("#1C1C1E")
                    .Padding(16, 12))
            .Footer(
                ForgeDsl
                    .Label(ForgeDsl.Lit("End"))
                    .FontSize(16)
                    .TextColor("#1C1C1E")
                    .Padding(16, 12))
            .ItemsLayout(new VerticalGridItemsLayout(2))
            .HeightRequest(340)
            .BackgroundColor("#F7F5F2")
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/collection-view")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/collection-view", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogCollectionView");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .CollectionView("rows", CatalogViews.Row())
            .Header(CatalogViews.Mark("Rows"))
            .Footer(CatalogViews.Mark("End"))
            .ItemsLayout(new VerticalGridItemsLayout(2))
            .HeightRequest(340)
            .BackgroundColor(ExampleViews.Paper)
            .VStart();
    }
}
