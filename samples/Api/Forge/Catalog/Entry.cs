using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// The entry text is entry. Placeholder is entry.
/// </summary>
internal static class Entry
{
    internal const string Version = "catalog-entry";

    internal const string Title = "Entry";

    internal const string Note = "The entry text is entry. Placeholder is entry.";

    internal const string Dsl = """
        ForgeDsl
            .Entry(ForgeDsl.Lit("entry"))
            .Placeholder("entry");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/entry");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/entry", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogEntry");

    private static ComponentNode Body()
    {
        return CatalogViews.Field(
            ForgeDsl
                .Entry(ForgeDsl.Lit("entry"))
                .Placeholder("entry"));
    }
}
