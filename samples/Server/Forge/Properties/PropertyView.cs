using ReactorForge.DSL;

namespace Server.Forge.Properties;

/// <summary>
/// The row title the collection examples repeat.
/// </summary>
internal static class PropertyView
{
    internal static ComponentNode Row() => ForgeDsl.Label(ForgeDsl.Path("title")).FontSize(22).TextColor(ExampleViews.Ink).Padding(16, 8);
}
