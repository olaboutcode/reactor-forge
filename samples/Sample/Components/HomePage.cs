namespace Sample.Components;

sealed class HomePage : Component
{
    public override VisualNode Render() =>
        ContentPage("Reactor.Forge",
            VStack(
                Label("Reactor.Forge"),
                Label("Server-driven UI for MauiReactor.")
            )
            .Spacing(12)
            .Center()
        );
}
