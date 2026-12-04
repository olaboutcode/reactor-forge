# Reactor.Forge

Server-driven UI for .NET MAUI and MauiReactor. The server sends a layout. The app assembles it from registered components. Feature flags and copy changes ship by changing the payload, not by submitting a new build.

The structure carries no domain data. A second JSON document carries the data. `Forge.Render` binds one to the other while it builds the MauiReactor tree.

Composition is the point. A screen is primitives inside primitives. A card is a template of those same primitives. Forge registers the MauiReactor primitive set itself, so an app writes only the components it invented and the primitives it wants to replace.

Date: 2026-12-04.

## Packages

| Project | Namespace | Call |
|---|---|---|
| `src/ReactorForge.DSL` | `ReactorForge.DSL` | `ForgeDsl` builds the document on the server. |
| `src/ReactorForge` | `ReactorForge` | `Forge` parses and renders it on the client. |

`Forge` is a static type, in the same way Reactor.Motion exposes `Motion`. `ForgeDsl` is the server builder. The MAUI client does not reference the DSL. The ASP.NET host does not reference the MAUI client. Both sides share the document shape.

`samples/Api` is the local host. It is not a package.

## Two kinds of UI

Declarative, and sent in the document:

- Which components appear, and in what order.
- Which data key feeds a label, an image, or a list.
- Which action opens a screen, opens a popup, or submits a form.
- Which motion plays on which node.

Imperative, and written in the app:

- The navigation shell, the back stack, and the edge swipe.
- Drag, pinch, scrubbing, audio, and the lock screen.
- Drawing that has to stay at sixty frames a second.
- Auth and payment.

## Document

A document has a version, a map of component templates, and a map of screens.

```json
{
  "version": "2026-12-04.1",
  "components": {},
  "screens": {}
}
```

`Forge.Parse` reads this JSON, checks it, and caches the result for that version. A later fetch with the same version reuses the cached tree. `Forge.Render` is the hot path.

## Composition

A complex component is a named template of smaller ones. `prayer-card` is not a C# class. It is a `vStack`, a tap, and two `label` nodes. The server rearranges the card by editing that template. The same template can sit on more than one screen.

```json
{
  "components": {
    "prayer-card": {
      "name": "vStack",
      "actions": [
        { "source": "tap", "navigate": { "screen": "player" } }
      ],
      "motions": [
        { "name": "fade-in", "target": "title", "duration": 280, "trigger": "appear" }
      ],
      "children": [
        { "name": "label", "id": "title", "value": "title" },
        { "name": "label", "value": "author.city" }
      ]
    }
  },
  "screens": {
    "home": {
      "name": "collectionView",
      "items": "prayers",
      "children": [ { "name": "prayer-card" } ]
    },
    "player": {
      "name": "page",
      "children": [
        { "name": "label", "value": "title" },
        { "name": "label", "value": "author.city" }
      ]
    }
  }
}
```

`Render` resolves a name in this order:

1. A template in this document's `components` map expands in place.
2. Otherwise the client registry supplies the factory.

A template is a new name. It does not replace a primitive. Replacing `label` is a client registration, and every template that uses `label` then gets that factory.

## Registry

Forge registers the MauiReactor primitives before the app starts. The document name is the factory name in camelCase: `label`, `button`, `image`, `entry`, `vStack`, `hStack`, `grid`, `scrollView`, `collectionView`, and the rest of the MauiReactor set. An app does not register those to use them.

`Forge.Component` adds a name or replaces one. The same call does both. A second registration of an existing name replaces the factory.

```csharp
Forge.Component("badge", (value, children, actions) =>
    Border(Label(value.GetValue<string>())));

Forge.Component("label", (value, children, actions) =>
    Label(value.GetValue<string>()).TextColor(Colors.White));
```

`badge` is new. The second call overrides the built-in `label`. A template, a screen, or another component that names `label` uses the override. A scrubber or a map is registered the same way and then placed in a template as a leaf. The server decides where it sits. The app decides how it draws.

## Data

The data document is separate:

```json
{
  "prayers": [
    { "id": "p1", "title": "Morning Prayer", "author": { "city": "Kigali" } }
  ]
}
```

```csharp
Forge.Render(document, "home", data);
```

`items` and `value` are keys into that JSON, not text and not C# property paths. `author.city` means: index `author`, then index `city`. The current row is the scope, so `title` reads the row's title. A nested list gives the inner row the name `item` and keeps the outer row's name.

`Parse` splits each key once and stores the segments on the node. `Render` walks a `JsonNode` with those segments. It does not call `GetProperty`, and it does not compile expression trees. Both of those break an iOS AOT publish. Dictionary and `JsonNode` indexing do not.

A built-in `label` turns the resolved value into `Label(...)`. A built-in `vStack` turns the rendered children into `VStack(...)` and attaches the node's `actions`. An override uses that same shape. A typed custom leaf deserializes its node with the app's `JsonSerializerContext`. That is the AOT-safe serializer. Forge never learns the `Prayer` type.

## Node

Every node in a template or a screen has the same shape. A field the node does not use is omitted.

| Field | Role |
|---|---|
| `name` | Primitive or template name. |
| `id` | Address a motion uses. |
| `value` | Key path for a single-value primitive such as a label. |
| `items` | Key path of the array a collection repeats. |
| `children` | Nested nodes. For a collection, the child is the row template. |
| `actions` | What the node can do: open a screen, open a popup, or submit a form. |
| `motions` | Reactor.Motion instructions. |

## Navigation

Opening a screen is one action. The same `actions` list can open a popup or submit a form. The payload does not contain a back stack.

```json
{ "source": "tap", "navigate": { "screen": "player" } }
{ "source": "tap", "popup": "confirm" }
{ "source": "submit", "form": "prayer" }
```

`Render` calls the navigator with the current row. The app owns `Shell`:

```csharp
Forge.Navigate((screen, item) =>
    Shell.Current.GoToAsync(screen, item));
```

The player screen is rendered with the prayer the app loaded for that row. Going back is an action, `{ "action": "back" }`, and does not name a screen. The app owns the popup and the form submit the same way it owns `Shell`.

## Motion

A motion is an instruction on the node, not a value on a label. `name` is the recipe the app registered. `target` is a child `id`. `after` is another motion's name. `stagger` is the step, in milliseconds, between repeated rows.

```json
{
  "name": "slide-in",
  "target": "card",
  "duration": 280,
  "delay": 80,
  "after": "fade-in",
  "trigger": "appear"
}
```

```csharp
Forge.Motion("fade-in", props =>
    Motion.Define(m => m.FadeIn().WithDuration(props.Duration).WithDelay(props.Delay)));
```

`Render` builds the children, then plays each motion on the way back up. The page still only receives the `VisualNode` from `Forge.Render`. The default trigger is the node appearing. A drag or a scrub stays in the app.

## Server DSL

`ForgeDsl` is how the ASP.NET host builds the document above. The host returns that document. It does not return MauiReactor nodes.

```csharp
ForgeDsl.Define("prayer-card",
    ForgeDsl.VStack(
        ForgeDsl.Label("title").Id("title"),
        ForgeDsl.Label("author.city"))
    .On("tap", ForgeDsl.Navigate("player"))
    .Motion(ForgeDsl.Play("fade-in", target: "title", duration: 280)));

ForgeDsl.Screen("home",
    ForgeDsl.CollectionView("prayers", ForgeDsl.Use("prayer-card")));
```

Each MauiReactor primitive has a matching `ForgeDsl` method. `Define` stores a template. `Use` places it.

## What this design refuses

- Reflection over app types, and `Expression.Compile()`, because iOS AOT cannot keep them.
- Domain text inside the structure. The server does not pre-fill `"Morning Prayer"` into the layout.
- A JSON dump of every MAUI property. The document names a MauiReactor primitive and supplies its value, children, actions, and motions. It does not restate the control's property set.
- A public node kind for layout, slot, and motion. Those are fields and templates on the one node shape. The author does not pick a class.

## Implementation

The code still has the earlier node: `Name`, `Bindings` of `{ "expression": "..." }`, and `Children`. `Forge.Parse` deserializes that node. `Forge.Render` takes a factory dictionary and does not take the data document.

Do these in order. Each one is shippable on its own, and each one leaves the tests green.

1. **Node shape.** Replace `Bindings` with the fields in the node table: `id`, `value`, `items`, `actions`, `motions`. JSON omits empty fields. DSL tests round-trip a label and a stack. An action can open a screen, open a popup, or submit a form.
2. **Document.** Add `version`, `components`, and `screens`. `Forge.Parse` returns a document. `ForgeDsl.Define`, `Screen`, and `Use` build one. The sample API returns that document.
3. **DSL primitives.** Add `ForgeDsl.Label`, `VStack`, `CollectionView`, `Id`, `On`, `Navigate`, and `Play`. They only fill the node. No rendering.
4. **Key segments.** `Parse` splits each `value` and `items` path on `.` and stores the segments. A test covers `author.city`. No data is read yet.
5. **Registry.** `Forge.Component` adds a name or replaces one. `Forge.Render` uses that registry and stops taking a factory dictionary. A test registers `label`, then replaces it.
6. **Render a tree.** `Forge.Render(document, screen, data)` walks children, resolves `value` on a `JsonNode`, and passes the value and the child nodes to the factory. One test label is enough. No built-in registry yet.
7. **Templates.** A name in `components` expands before the registry is consulted. A test renders `prayer-card` with no C# factory for that name. A template cannot replace `label`.
8. **Collections.** `items` selects the array. The child is the row template and repeats once per element. The row is the scope for `value`.
9. **Layout primitives.** Register `page`, `vStack`, `hStack`, `grid`, and `scrollView`. Each maps children onto the matching MauiReactor node.
10. **Content primitives.** Register `label`, `button`, `image`, and `entry`. Each maps `value` onto the matching MauiReactor node.
11. **CollectionView.** Register `collectionView` so issue 8 renders through the built-in instead of a test factory.
12. **Navigation.** Screen actions become callbacks on the factory. `Forge.Navigate` receives the screen name and the current row. `action: back` is the other path. The sample shell performs the navigation. A popup and a form submit stay in the app.
13. **Motion.** `Forge.Motion` registers a Reactor.Motion recipe. `Render` plays each motion on the child `id` after the children exist. `after` and `stagger` are part of this issue.
14. **Version cache.** `Forge.Parse` returns the cached document when `version` is unchanged.
15. **Sample screen.** Point `samples/Api` and `samples/Sample` at the home collection and the player screen from this document.
