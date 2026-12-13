using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// The switch is on. ThumbColor is white.
/// </summary>
internal static class Switch
{
    internal const string Version = "catalog-switch";

    internal const string Title = "Switch";

    internal const string Note = "The switch is on. ThumbColor is white.";

    internal const string Dsl = """
        ForgeDsl
            .Switch(ForgeDsl.Lit(value: true))
            .ThumbColor("#FFFFFF")
            .Margin(24)
            .HStart()
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/switch");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/switch", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogSwitch");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .Switch(ForgeDsl.Lit(value: true))
            .ThumbColor(ExampleViews.White)
            .Margin(24)
            .HStart()
            .VStart();
    }
}
