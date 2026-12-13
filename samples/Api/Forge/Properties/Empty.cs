using ReactorForge.DSL;

namespace Api.Forge.Properties;

/// <summary>
/// The items path is none. The data document sets none to an empty array. EmptyView is the label None, so that label is what the collection shows.
/// </summary>
internal static class Empty
{
    internal const string Version = "properties-empty";

    internal const string Title = "Empty";

    internal const string Note = "The items path is none. The data document sets none to an empty array. EmptyView is the label None, so that label is what the collection shows.";

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/empty", () => ExamplePage.Serve(Version, Title, Note, Body())).WithName("GetPropertiesEmpty");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .CollectionView("none", PropertyView.Row())
            .EmptyView(ForgeDsl.Label(ForgeDsl.Lit("None")).FontSize(22).TextColor(ExampleViews.Ink))
            .HeightRequest(72)
            .BackgroundColor(ExampleViews.Paper);
    }
}
