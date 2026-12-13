using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// The stepper value is 2.
/// </summary>
internal static class Stepper
{
    internal const string Version = "catalog-stepper";

    internal const string Title = "Stepper";

    internal const string Note = "The stepper value is 2.";

    internal const string Dsl = """
        ForgeDsl
            .Stepper(ForgeDsl.Lit(2))
            .Margin(24)
            .HStart()
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/stepper");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/stepper", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogStepper");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .Stepper(ForgeDsl.Lit(2))
            .Margin(24)
            .HStart()
            .VStart();
    }
}
