using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// The check box is checked. Color is the primary color.
/// </summary>
internal static class CheckBox
{
    internal const string Version = "catalog-check-box";

    internal const string Title = "Check box";

    internal const string Note = "The check box is checked. Color is the primary color.";

    internal const string Dsl = """
        ForgeDsl
            .CheckBox(ForgeDsl.Lit(value: true))
            .Color("#512BD4")
            .Margin(24)
            .HStart()
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/check-box");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/check-box", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogCheckBox");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .CheckBox(ForgeDsl.Lit(value: true))
            .Color(ExampleViews.Primary)
            .Margin(24)
            .HStart()
            .VStart();
    }
}
