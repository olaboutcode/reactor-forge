using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// The radio button shows the literal radioButton.
/// </summary>
internal static class RadioButton
{
    internal const string Version = "catalog-radio-button";

    internal const string Title = "Radio button";

    internal const string Note = "The radio button shows the literal radioButton.";

    internal const string Dsl = """
        ForgeDsl
            .RadioButton(ForgeDsl.Lit("radioButton"))
            .Margin(24)
            .HStart()
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/radio-button");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/radio-button", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogRadioButton");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .RadioButton(ForgeDsl.Lit("radioButton"))
            .Margin(24)
            .HStart()
            .VStart();
    }
}
