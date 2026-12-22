using ReactorForge.DSL;

namespace Server.Forge.Catalog;

/// <summary>
/// Items are choices. ItemDisplayBinding is a dot, so each item is text. The value is One. The data document sets choices to One through Four.
/// </summary>
internal static class Picker
{
    internal const string Title = "Picker";

    internal const string Note = "Items are choices. ItemDisplayBinding is a dot, so each item is text. The value is One. The data document sets choices to One through Four.";

    internal const string Dsl = """
        ForgeDsl
            .Picker(ForgeDsl.Lit("One"))
            .Items(ForgeDsl.Path("choices"))
            .ItemDisplayBinding(".")
            .HeightRequest(44)
            .Title("picker")
            .Margin(24)
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/picker")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/picker", () => ExamplePage.Serve(Title, Note, Dsl, App, CatalogData.Choices, Body())).WithName("GetCatalogPicker");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .Picker(ForgeDsl.Lit("One"))
            .Items(ForgeDsl.Path("choices"))
            .ItemDisplayBinding(".")
            .HeightRequest(44)
            .Title("picker")
            .Margin(24)
            .VStart();
    }
}
