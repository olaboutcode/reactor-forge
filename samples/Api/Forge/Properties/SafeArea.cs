using ReactorForge.DSL;

namespace Api.Forge.Properties;

/// <summary>
/// SafeAreaEdges sets each edge. Left is None. Top is Container. Right is SoftInput combined with Container. Bottom is All.
/// </summary>
internal static class SafeArea
{
    internal const string Version = "properties-safe-area";

    internal const string Title = "Safe area";

    internal const string Note = "SafeAreaEdges sets each edge. Left is None. Top is Container. Right is SoftInput combined with Container. Bottom is All.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .Label(ForgeDsl.Lit("Edges"))
                    .FontSize(22))
            .SafeAreaEdges(new SafeAreaEdges(
                SafeAreaRegions.None,
                SafeAreaRegions.Container,
                SafeAreaRegions.SoftInput | SafeAreaRegions.Container,
                SafeAreaRegions.All));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/properties/safe-area")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/safe-area", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetPropertiesSafeArea");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .VStack(
                ForgeDsl
                    .Label(ForgeDsl.Lit("Edges"))
                    .FontSize(22)
                    .TextColor(ExampleViews.Ink))
            .Padding(16)
            .BackgroundColor(ExampleViews.Paper)
            .SafeAreaEdges(new SafeAreaEdges(
                SafeAreaRegions.None,
                SafeAreaRegions.Container,
                SafeAreaRegions.SoftInput | SafeAreaRegions.Container,
                SafeAreaRegions.All));
    }
}
