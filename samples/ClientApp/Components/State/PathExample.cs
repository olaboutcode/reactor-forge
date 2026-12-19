using System.Text.Json.Nodes;

namespace ClientApp.Components.State;

/// <summary>
/// State stores copied as the text Empty. Set writes the path source into copied.
/// </summary>
internal sealed class PathExample : Component
{
    // The data document sets source to the text Copied.
    static readonly JsonNode Data = SampleData.Parse("""{ "source": "Copied" }""");

    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Path")
            .Path("/state/path")
            .Data(Data)
            .Section(true);
    }
}
