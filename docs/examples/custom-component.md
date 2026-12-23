# Custom component

A custom component is a name the app draws. The server sets `Custom` for a name outside the generated table. The app registers a factory and reads the map.

## Server

```csharp
using ReactorForge.DSL;

var document = ForgeDsl.Document().Page(
    "home",
    ForgeDsl.Component("badge")
        .Value(ForgeDsl.Path("item.tag"))
        .Custom("caption", ForgeDsl.Lit("New"))
        .Margin(24, 8));
```

`caption` is a custom property. `margin` stays in `properties`. The factory receives both, because `badge` is not a catalog primitive. `Value` is the path `item.tag`. An unknown name in `properties` on a catalog primitive such as `label` fails `Parse`. `Custom("fontSize")` on that label also fails, because `fontSize` is a generated property. `Custom("caption")` on the label stays in the custom map, and the packed properties still apply.

## Data

```json
{ "item": { "tag": "Ada" } }
```

## App

Register the factory before render. `ComponentPropertiesFactory` receives `value`, `children`, and `properties`.

```csharp
using System.Text.Json.Nodes;
using ReactorForge;

builder.UseReactorForge(forge => forge.RegisterComponent("badge", Draw));

static VisualNode Draw(
    JsonNode? value,
    IReadOnlyList<VisualNode> children,
    IReadOnlyDictionary<string, JsonNode?> properties)
{
    var tag = value is JsonValue text && text.TryGetValue<string>(out var title) ? title : "";
    var caption = properties.TryGetValue("caption", out var found)
        && found is JsonValue cap
        && cap.TryGetValue<string>(out var written)
        ? written
        : tag;
    return new MauiReactor.Label().Text(caption);
}
```

`ComponentFactory` receives `value` and `children` and drops the map. A catalog name still applies its packed properties and passes the custom map, which is empty when the node sets none. A replacement for `entry` does not seed screen state or record keystrokes.

The property rules are in [Document model](../document-model.md#custom-properties).
