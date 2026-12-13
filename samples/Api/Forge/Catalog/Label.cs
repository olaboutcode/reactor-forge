using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// The label shows the literal label.
/// </summary>
internal static class Label
{
    internal const string Version = "catalog-label";

    internal const string Title = "Label";

    internal const string Note = "The label shows the literal label.";

    internal const string Dsl = """
        ForgeDsl
            .Label(ForgeDsl.Lit("label"))
            .FontSize(22)
            .Margin(24)
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/label");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/label", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogLabel");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit("label"))
            .FontSize(22)
            .Margin(24)
            .VStart();
    }
}
