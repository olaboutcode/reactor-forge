# Form

The captions are literals in the structure. The typed values are screen state on the page. `Submit` hands that bag to the host.

## Server

`State` on the page root sets the initial literals. Each `Entry` id is the key. Keystrokes write that key. `Lit` and `Placeholder` are presentation literals, so those characters are part of the layout.

```csharp
using ReactorForge.DSL;

var document = ForgeDsl.Document().Page(
    "home",
    ForgeDsl.VStack(
        ForgeDsl.Label(ForgeDsl.Lit("Profile")).FontSize(22),
        ForgeDsl.Entry(ForgeDsl.Path("name")).Id("name").Placeholder("Name"),
        ForgeDsl.Entry(ForgeDsl.Path("city")).Id("city").Placeholder("City"),
        ForgeDsl.Button(ForgeDsl.Lit("Save"))
            .On("submit", ForgeDsl.Submit("profile", "name", "city")))
        .Spacing(12)
        .Padding(24)
        .State("name", "")
        .State("city", ""));
```

`Label(ForgeDsl.Lit("Profile"))` does not read the data document. `Entry(Path("name"))` reads `name`. That path seeds the key when the value is a literal and the bag does not hold it yet. A missing path stores nothing. `State` puts the empty literal in the bag first, so the field starts empty. An empty string is a literal.

The snapshot is the names passed to `Submit`. The values are the screen state for those keys. The lowered document stays cached while the view holds it. The bag lives with the render.

## App

```csharp
using ReactorForge;

Forge.Submit((form, fields, row, state) =>
{
    var name = fields["name"];
    var city = fields["city"];
});

new ForgeView()
    .Url("http://localhost:5080/forge")
    .Page("home");
```

A submit with no handler throws `InvalidOperationException` when the action runs. The literal rules are in [Document model](../document-model.md#local-literals). Screen state is in the [reference](../reference.md#screen-state).
