# List with cases

One child is the row for every item. Several children are a case list: `Case`, `Case`, `Default`.

## One row

```csharp
ForgeDsl.CollectionView(ForgeDsl.Path("rows"), ForgeDsl.Label(ForgeDsl.Path("title")));
```

Every item uses that label. `title` reads the row.

## Case, Case, Default

```csharp
ForgeDsl.CollectionView(
    ForgeDsl.Path("rows"),
    ForgeDsl.Label(ForgeDsl.Path("title"))
        .Case(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article"))),
    ForgeDsl.Label(ForgeDsl.Path("title"))
        .Case(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("audio"))),
    ForgeDsl.Label(ForgeDsl.Path("title")).Default());
```

Call `Case` on the row and pass the condition. Call `Default` on the last child. `Default` takes no condition. The first true case builds the row. One matches the article case. Two matches the audio case. Three is `other`, so `Default` builds that row.

A collection child cannot set `When`. `When` skips a node. `Case` picks a row. See [Document model](../document-model.md#lists-cases-and-default).

## Data

```json
{
  "rows": [
    { "title": "One", "kind": "article" },
    { "title": "Two", "kind": "audio" },
    { "title": "Three", "kind": "other" }
  ]
}
```

## App

```csharp
using System.Text.Json.Nodes;
using ReactorForge;

new ForgeView()
    .Url("http://localhost:5080/forge")
    .Data(JsonNode.Parse(
        """
        { "rows": [
          { "title": "One", "kind": "article" },
          { "title": "Two", "kind": "audio" },
          { "title": "Three", "kind": "other" }
        ] }
        """)!)
    .Page("home");
```

`key` reuses a row when the path returns the same string. A missing key keeps the index. The rules are in the [reference](../reference.md#lists).
