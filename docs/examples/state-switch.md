# State switch

`ForgeDsl.State(path)` shows one child for the value of a path. `Case` matches a literal. `Default` matches the rest. `Default` can be omitted.

The sample serves the page switch at `GET /when/page-switch` and the row switch at `GET /when/row-switch`.

## Page

```csharp
ForgeDsl.VStack(
    ForgeDsl.State("state.mode")
        .Case("one", ForgeDsl.Label(ForgeDsl.Lit("One")))
        .Case("two", ForgeDsl.Label(ForgeDsl.Lit("Two")))
        .Default(ForgeDsl.Label(ForgeDsl.Lit("Other"))))
    .State("mode", "one");
```

The page root holds the bag. The switch reads `state.mode`. The first render shows One. A `set` of `mode` to `two` shows Two. Any other value shows Other.

`Parse` lowers the switch to a `vStack`. The One label has `when` of `eq` on `state.mode` and `"one"`. Two has the same check for `"two"`. Other has `when` of `not` over those two checks. Render skips the labels whose `when` is false.

## Row

```csharp
ForgeDsl.CollectionView(
    ForgeDsl.Path("rows"),
    ForgeDsl.State("kind")
        .Case("article", ForgeDsl.Label(ForgeDsl.Path("title")))
        .Case("audio", ForgeDsl.Label(ForgeDsl.Lit("Audio")))
        .Default(ForgeDsl.Label(ForgeDsl.Lit("Other"))));
```

Inside the row, `kind` reads that row. One is `article` and shows its title. Two is `audio` and shows Audio. Three is `other` and shows Other.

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

`Check` rejects two cases that lower to the same opcodes. A switch with no `Default` shows nothing when the value matches no case. The field rules are in [Document model](../document-model.md#state-switch).
