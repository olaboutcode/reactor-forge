using System.Text.Json.Nodes;

namespace ClientApp.Components.CustomComponents;

/// <summary>
/// models are the four slides. Each slide has a title, a subTitle, and a description.
/// </summary>
internal static class IndicatorData
{
    internal static readonly JsonNode Document = SampleData.Parse(
        """
        {
          "models": [
            {
              "title": "Lorem Ipsum Dolor Sit Amet",
              "subTitle": "Consectetur Adipiscing Elit",
              "description": "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed in libero non quam accumsan sodales vel vel nunc."
            },
            {
              "title": "Praesent Euismod Tristique",
              "subTitle": "Vestibulum Fringilla Egestas",
              "description": "Praesent euismod tristique vestibulum. Vivamus vestibulum justo in massa aliquam, id facilisis odio feugiat. Duis euismod massa id elit imperdiet."
            },
            {
              "title": "Aliquam Erat Volutpat",
              "subTitle": "Aenean Feugiat In Mollis",
              "description": "Aliquam erat volutpat. Aenean feugiat in mollis ac. Nullam eget justo ut orci dictum auctor."
            },
            {
              "title": "Suspendisse Tincidunt",
              "subTitle": "Faucibus Ligula Quis",
              "description": "Suspendisse tincidunt, arcu eget auctor efficitur, nulla justo tristique neque, et fermentum orci ante eget nunc."
            }
          ]
        }
        """);
}
