using ReactorForge.DSL;

namespace Server.Forge.Properties;

/// <summary>
/// Header is the label Rows. Footer is the label End. The items path is rows. The data document sets rows to One, Two, and Three. Each row shows that title.
/// </summary>
internal static class Collection
{
    internal const string Title = "Collection";

    internal const string Note = "Header is the label Rows. Footer is the label End. The items path is rows. The data document sets rows to One, Two, and Three. Each row shows that title.";

    internal const string Dsl = """
        ForgeDsl
            .CollectionView(
                ForgeDsl.Path("rows"),
                ForgeDsl.Label(ForgeDsl.Path("title")).FontSize(22))
            .Header(ForgeDsl.Label(ForgeDsl.Lit("Rows")))
            .Footer(ForgeDsl.Label(ForgeDsl.Lit("End")));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/properties/collection")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/collection", () => ExamplePage.Serve(Title, Note, Dsl, App, PropertyData.Rows, Body())).WithName("GetPropertiesCollection");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .CollectionView(ForgeDsl.Path("rows"), PropertyView.Row())
            .Header(ExampleViews.Heading("Rows"))
            .Footer(ExampleViews.Note("End"))
            .HeightRequest(240)
            .BackgroundColor(ExampleViews.Paper);
    }
}
