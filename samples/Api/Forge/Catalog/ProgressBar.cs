using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// Progress is 0.6. ProgressColor is the primary color.
/// </summary>
internal static class ProgressBar
{
    internal const string Version = "catalog-progress-bar";

    internal const string Title = "Progress bar";

    internal const string Note = "Progress is 0.6. ProgressColor is the primary color.";

    internal const string Dsl = """
        ForgeDsl
            .ProgressBar(ForgeDsl.Lit(0.6))
            .ProgressColor("#512BD4")
            .Margin(24)
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/progress-bar");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/progress-bar", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogProgressBar");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .ProgressBar(ForgeDsl.Lit(0.6))
            .ProgressColor(ExampleViews.Primary)
            .Margin(24)
            .VStart();
    }
}
