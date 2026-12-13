using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// The editor text is editor. The editor is 120 tall.
/// </summary>
internal static class Editor
{
    internal const string Version = "catalog-editor";

    internal const string Title = "Editor";

    internal const string Note = "The editor text is editor. The editor is 120 tall.";

    internal const string Dsl = """
        ForgeDsl
            .Editor(ForgeDsl.Lit("editor"))
            .HeightRequest(120);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/editor");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/editor", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogEditor");

    private static ComponentNode Body()
    {
        return CatalogViews.Field(
            ForgeDsl
                .Editor(ForgeDsl.Lit("editor"))
                .HeightRequest(120));
    }
}
