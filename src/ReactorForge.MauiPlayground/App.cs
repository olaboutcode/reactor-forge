using MauiReactor;

namespace ReactorForge.MauiPlayground;

/// <summary>
/// Hosts the share-URL preview.
/// </summary>
internal sealed class App : Component
{
    public override VisualNode Render() => new PreviewPage();
}
