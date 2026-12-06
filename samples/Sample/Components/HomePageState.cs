using System.Text.Json.Nodes;

namespace Sample.Components;

sealed class HomePageState
{
    public string Url { get; set; } = "http://localhost:5257/forge";

    public string Screen { get; set; } = "home";

    public JsonNode? Row { get; set; }

    public List<Visit> Pages { get; set; } = [];

    public sealed record Visit(string Url, JsonNode? Data);
}
