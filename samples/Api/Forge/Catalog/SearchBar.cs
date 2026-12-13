using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// The search text is search. Placeholder is searchBar.
/// </summary>
internal static class SearchBar
{
    internal const string Version = "catalog-search-bar";

    internal const string Title = "Search bar";

    internal const string Note = "The search text is search. Placeholder is searchBar.";

    internal const string Dsl = """
        ForgeDsl
            .SearchBar(ForgeDsl.Lit("search"))
            .Placeholder("searchBar")
            .Margin(24)
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/search-bar");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/search-bar", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogSearchBar");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .SearchBar(ForgeDsl.Lit("search"))
            .Placeholder("searchBar")
            .Margin(24)
            .VStart();
    }
}
