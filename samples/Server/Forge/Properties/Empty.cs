using ReactorForge.DSL;

namespace Server.Forge.Properties;

/// <summary>
/// The items path is none. The data document sets none to an empty array. EmptyView is the label None, so that label is what the collection shows.
/// </summary>
internal static class Empty
{
    internal const string Title = "Empty";

    internal const string Note = "The items path is none. The data document sets none to an empty array. EmptyView is the label None, so that label is what the collection shows.";

    internal const string Dsl = """
        ForgeDsl
            .CollectionView(
                ForgeDsl.Path("none"),
                ForgeDsl.Label(ForgeDsl.Path("title")).FontSize(22))
            .EmptyView(
                ForgeDsl
                    .Label(ForgeDsl.Lit("None"))
                    .FontSize(22));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/properties/empty")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/empty", () => ExamplePage.Serve(Title, Note, Dsl, App, PropertyData.None, Body())).WithName("GetPropertiesEmpty");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .CollectionView(ForgeDsl.Path("none"), PropertyView.Row())
            .EmptyView(ForgeDsl.Label(ForgeDsl.Lit("None")).FontSize(22).TextColor(ExampleViews.Ink))
            .HeightRequest(72)
            .BackgroundColor(ExampleViews.Paper);
    }
}
