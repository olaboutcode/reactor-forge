using MauiReactor;
using ReactorForge;

namespace ForgeClient;

internal sealed class App : Component
{
    public override VisualNode Render() =>
        ContentPage(new ForgeView().Url("http://localhost:5080/forge"));
}
