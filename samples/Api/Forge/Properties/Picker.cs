using ReactorForge.DSL;

namespace Api.Forge.Properties;

/// <summary>
/// ItemDisplayBinding is the path on each item. The items path is cities. The data document sets cities to Kigali, Paris, and Nairobi. Each item is text, so the path is a dot, and the picker shows that text. The value is Kigali.
/// </summary>
internal static class Picker
{
    internal const string Version = "properties-picker";

    internal const string Title = "Picker";

    internal const string Note = "ItemDisplayBinding is the path on each item. The items path is cities. The data document sets cities to Kigali, Paris, and Nairobi. Each item is text, so the path is a dot, and the picker shows that text. The value is Kigali.";

    internal const string Dsl = """
        ForgeDsl
            .Picker(ForgeDsl.Lit("Kigali"))
            .Items("cities")
            .ItemDisplayBinding(".")
            .Title("City");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/properties/picker")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/picker", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetPropertiesPicker");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .Picker(ForgeDsl.Lit("Kigali"))
            .Items("cities")
            .ItemDisplayBinding(".")
            .Title("City")
            .HeightRequest(44);
    }
}
