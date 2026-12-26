# Helpers

`Tabs`, `Expandable`, `Field`, and `Form` write catalog nodes and a state switch. A host that references the DSL can write them. The document has no extra node name.

## Tabs

```csharp
ForgeDsl.Tabs(
    "section",
    ForgeDsl.Tab("one", "One", ForgeDsl.Label(ForgeDsl.Lit("One"))),
    ForgeDsl.Tab("two", "Two", ForgeDsl.Label(ForgeDsl.Lit("Two"))))
    .State("section", "one");
```

The page root holds the bag. The buttons write `section`. The switch reads `state.section`. The first render shows One. A tap on Two shows Two.

The sample serves this at `GET /helpers/tabs`.

## Expandable

```csharp
ForgeDsl.Expandable(
    "open",
    "Details",
    ForgeDsl.Label(ForgeDsl.Lit("The body")))
    .State("open", false);
```

The button writes `Not` of `state.open`. The body is the `true` case. The page starts closed. The first tap shows the body.

The sample serves this at `GET /helpers/expandable`.

## Form

```csharp
ForgeDsl.Form(
    "profile",
    "Save",
    ForgeDsl.Field("name", "Name"),
    ForgeDsl.Field("city", "City"))
    .Spacing(16);
```

`Field` writes an entry. The id and the value path are the same key. `Form` stacks the fields and a submit button. `Submit` names `profile` and omits the field list, so the snapshot is every entry id. `SubmitButton` names the fields when the snapshot is a list.

The sample serves this at `GET /helpers/form`.

A key that is not one identifier throws `ArgumentException`. A repeated tab value throws `ArgumentException`. The switch rules are in [Document model](../document-model.md#state-switch).
