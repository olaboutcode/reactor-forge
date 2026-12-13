using ReactorForge.DSL;

namespace Api.Forge.Properties;

/// <summary>
/// Header is the label Rows. Footer is the label End. The items path is rows. The data document sets rows to One, Two, and Three. Each row shows that title.
/// </summary>
internal static class Collection
{
    internal const string Version = "properties-collection";

    internal const string Title = "Collection";

    internal const string Note = "Header is the label Rows. Footer is the label End. The items path is rows. The data document sets rows to One, Two, and Three. Each row shows that title.";

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/collection", () => ExamplePage.Serve(Version, Title, Note, Body())).WithName("GetPropertiesCollection");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .CollectionView("rows", PropertyView.Row())
            .Header(ExampleViews.Heading("Rows"))
            .Footer(ExampleViews.Note("End"))
            .HeightRequest(240)
            .BackgroundColor(ExampleViews.Paper);
    }
}
