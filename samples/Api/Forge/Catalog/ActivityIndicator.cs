using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// IsRunning is true. Color is the primary color.
/// </summary>
internal static class ActivityIndicator
{
    internal const string Version = "catalog-activity-indicator";

    internal const string Title = "Activity indicator";

    internal const string Note = "IsRunning is true. Color is the primary color.";

    internal const string Dsl = """
        ForgeDsl
            .ActivityIndicator()
            .IsRunning(true)
            .Color("#512BD4")
            .HeightRequest(48)
            .Margin(24)
            .HStart()
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/activity-indicator");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/activity-indicator", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogActivityIndicator");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .ActivityIndicator()
            .IsRunning(true)
            .Color(ExampleViews.Primary)
            .HeightRequest(48)
            .Margin(24)
            .HStart()
            .VStart();
    }
}
