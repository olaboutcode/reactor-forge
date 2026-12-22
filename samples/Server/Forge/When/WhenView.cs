using ReactorForge.DSL;

namespace Server.Forge.When;

/// <summary>
/// A row label. The prefix names which case or default built it.
/// </summary>
internal static class WhenView
{
    internal static ComponentNode Text(string prefix)
    {
        return ForgeDsl
            .Label(ForgeDsl.Concat(
                ForgeDsl.Lit(prefix + "kind is "),
                ForgeDsl.Path("kind"),
                ForgeDsl.Lit(". title is "),
                ForgeDsl.Path("title")))
            .FontSize(22)
            .TextColor(ExampleViews.Ink);
    }

    internal static Expr Kind(string kind) => ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit(kind));
}
