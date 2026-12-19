using ReactorForge;

namespace ClientApp.Components.Catalog;

/// <summary>
/// Key is id. Each row shows that id and the title. Open shows ada, grace, and lin. Later shows noor and ada, and ada keeps its row.
/// </summary>
internal sealed class KeyExample : Component
{
    private bool _later;

    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Key")
            .Path("/catalog/key")
            .Data(_later ? KeyData.Later : KeyData.Open)
            .Notice(_later ? "Later keeps ada." : "Open is ada, grace, and lin.")
            .OnIntent(Receive);
    }

    private void Receive(ForgeIntent intent)
    {
        if (intent is not NamedIntent named)
        {
            return;
        }

        var later = string.Equals(named.Name, "later", StringComparison.Ordinal);
        if (!later && !string.Equals(named.Name, "open", StringComparison.Ordinal))
        {
            return;
        }

        _later = later;
        Invalidate();
    }
}
