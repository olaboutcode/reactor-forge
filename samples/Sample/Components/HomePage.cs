using System.Text.Json.Nodes;
using ReactorForge;

namespace Sample.Components;

sealed class HomePage : Component
{
    const string DocumentUrl = "http://localhost:5257/forge";

    const string DataJson = """
        {
          "prayers": [
            { "id": "p1", "title": "Morning Prayer", "author": { "city": "Kigali" } }
          ]
        }
        """;

    static readonly JsonNode Data = JsonNode.Parse(DataJson) ?? throw new InvalidOperationException("The data document is empty.");

    public override VisualNode Render()
    {
        return new ForgeView()
            .Url(DocumentUrl)
            .Data(Data)
            .Screen("home")
            .Loading(() => ContentPage("Reactor.Forge", [Label("Loading the document.").Margin(24)]))
            .Rendered(page => page)
            .Failed(message => ContentPage("Reactor.Forge", [Label(message).Margin(24)]));
    }
}
