# Runtime

`Forge.Parse` reads the JSON. `Forge.Render` walks one page and returns a `VisualNode`. `UseReactorForge` registers one `IForgeService`. `ForgeView` injects that service, loads `Url`, and stores the phase.

## ForgeView and ForgeService

`ForgeService` is the implementation. `Render` uses JSON the caller already has. It also accepts a callback that returns the data document. `Load` fetches the structure from a URL and still takes the data node the caller already has. `Load` renders with an empty object when data is omitted.

The service creates an `HttpClient` with a timeout of 10 seconds. `ConfigureClient` replaces that client, or sets the base address and the default headers. The service does not dispose the client.

The service does not keep the data or the phase. Each `Render` starts from the page's initial literals. `ForgeView` keeps the screen state for the current page, and a later render uses that bag. Changing `Page` builds a new bag. A new url drops it. Disposing the view drops it. Forge does not cache or persist that bag.

Set `Url`, `Data`, `Page`, and `Cache`.

- `OnNavigation` receives a request to show a page, open a url, or go back.
- `OnIntent` receives a popup or a named intent.
- `OnTitle` receives the page title, or null when the phase is not `Rendered`.
- `Loading`, `Rendered`, and `Failed` are optional views.
- A blank url fails with `A document URL is required.`

`Data` accepts a node or a callback.

- The view stays on `Loading` until the callback completes.
- A new callback, and a new `Url`, cancel the one still running.
- A cancelled callback does not become `Failed`. Any other exception from the callback becomes `Failed`.
- A callback that returns null renders against an empty object.

The view renders again when `Data`, `Page`, `OnNavigation`, or `OnIntent` changes and a structure is already loaded. A new data callback for that page renders again and keeps the screen state.

The call shapes are in the [reference](reference.md#forgeservice) and [ForgeView](reference.md#forgeview).

## Caching

Two stores, and they hold different things.

`Forge.Parse` keeps the lowered document for one `version`. The cache holds the opcodes and the packed properties. The same version returns that document. Screen state is not part of it.

`ConfigureCache` keeps the structure JSON for a scope and a URL. The data document and the screen state stay out of that store. `Policy`, `Scope`, and `Store` return the same `ForgeCache`. A later `ConfigureCache` call replaces the earlier one.

| Policy | What it does |
|---|---|
| `None` | Fetches and leaves the store unread. This is the start. |
| `NetworkFirst` | Fetches, writes a body that parses and is accepted, and renders a fresh stored body when the request fails or times out. |
| `CacheFirst` | Renders a fresh stored body before the request returns, then fetches. The view updates when `version` changes. |
| `CacheOnly` | Renders the stored body and sends no request. A missing body is `Failed` with `A stored document is missing.` |

`maxAge` is optional.

- A null age stays fresh until a newer body arrives or the app clears that entry. A negative age is rejected.
- A failed fetch on `CacheFirst` or `NetworkFirst` leaves the stored body on screen, including an expired one.
- A missing body stays on `Loading` until the fetch finishes.
- A body that fails `Parse` is removed. A rejected body is not stored.

A version change keeps the scroll offset, focus, and carousel index of a node that still has the same id.

`Scope` is the app's label for whose copy of a URL is stored. The default is an empty string. `ClearAsync(null)` removes every label. `ClearAsync(scope)` removes one.

`Store` takes an `IForgeCacheStore`, or a delegate the service calls when it is created. The service does not dispose the store. A policy other than `None` with no store uses `ForgeFileCacheStore` under the MAUI cache directory. `new ForgeService(client)` keeps no store. A screen passes a policy to `Load` or to `ForgeView`. The store and the scope stay on the builder.

The file layout and the sample SQLite table are in the [reference](reference.md#document-cache).

## Lifecycle scenarios

A reader can answer “what happens if …” from this list. Policies are in the [table](#caching) above. Failures are in [Errors](#errors). Expressions stay inside the [expressiveness ceiling](architecture.md#expressiveness-ceiling). [ConfigureDebug](#configuredebug) reports which path ran. The callback is off until the app sets it.

`BindMotion` runs when `Render` builds the tree, and it does not start playback. `ForgeMotion.OnBind` receives the player.

### 1. First load (cold, no cache)

**Trigger.** The view mounts with a `Url`, and the store has no fresh body for that scope and URL.

**What Forge does.** The phase is `Loading`. A data callback is awaited first. `Load` fetches the structure. `Parse` lowers that `version` and keeps it. The validator runs, then `Render` builds the page from the page's initial literals and binds each motion.

**Preserved / reset.** The bag, the places, and the players start empty. Omitted data is an empty object.

**What the user sees.** The loading view, then the page. A blank URL or a rejected body is the failed view.

### 2. Same version, new data document

**Trigger.** `Data` changes, and the structure already loaded has the same `version`.

**What Forge does.** The view renders that structure again. `Parse` returns the lowered document it already stored. The host does not fetch. Motion binds again and stays stopped.

**Preserved / reset.** The page bag stays. Scroll offset, focus, and carousel index are written back onto the same `id`. The structure store is left as it is.

**What the user sees.** The same layout, with the new data values.

### 3. Version change with stable ids

**Trigger.** A fetch returns a new `version` for the open page.

**What Forge does.** `Parse` stores the new version. The view draws the new tree and binds motion again, still stopped. The [policy](#caching) writes the body when that policy stores one.

**Preserved / reset.** Scroll offset, focus, and carousel index return to a node that still has the same `id`. A changed `id` starts fresh. The bag stays while the page name stays, so a literal the bag already holds is kept. An entry `id` the bag does not hold is seeded from its value. A new page name builds a new bag from that page's initial literals.

**What the user sees.** The new layout, with those places restored.

### 4. Local literal update

**Trigger.** A `Set` action runs, or an `entry` with an `id` changes.

**What Forge does.** The write goes into the page bag. `Set` renders the page again. An entry renders again only when another node reads that key. A render binds motion again and leaves it stopped.

**Preserved / reset.** The structure, the data document, and the `version` stay. The bag keeps the new literal. An entry edit that no other node reads leaves the tree and the player in place.

**What the user sees.** Nodes that read `state.<key>` show the new literal. An entry no other node reads keeps the typed text on that control. A value outside the bag rules fails. See [Errors](#errors).

### 5. Async data callback and `CacheFirst`

**Trigger.** `Data` is a callback and `Cache` is `CacheFirst`.

**What Forge does.** The view stays on `Loading` until the callback returns. A null node is an empty object. A fresh stored body is drawn next, then the fetch runs. A different `version` replaces the tree and binds motion again. The same `version` leaves that tree in place.

**Preserved / reset.** The bag for the page stays. A failed fetch leaves the stored body on screen, including an expired one. The other policies are in the [table](#caching).

**What the user sees.** Loading, then the stored page once the callback returns, then the fetched page when its `version` changed. A missing stored body stays on loading until the fetch finishes.

### 6. Version change while a data callback is in flight

**Trigger.** The data callback has not returned, and a newer structure would carry another `version`.

**What Forge does.** This load fetches only after the callback returns, so the new version waits. A new callback, a new `Url`, or disposing the view cancels the callback and the load that is still running. A new callback on a page that already has a structure renders that structure and does not fetch, which drops the cancelled version. A new `Url` starts at `Loading` and fetches after its own callback.

**Preserved / reset.** A cancelled callback does not become `Failed`, and its node is dropped. A new `Url` clears the bag, the places, and the loaded structure. A new callback on the same page keeps the bag.

**What the user sees.** The loading view, or the page already shown, until the callback that is still current returns.

## ConfigureDebug

`ConfigureDebug` on `UseReactorForge` sets one callback. It is off until the app sets it. A later call replaces the earlier one. A null callback builds no event. There is no counter. A host that wants a count tallies the events.

```csharp
builder.UseReactorForge(forge => forge.ConfigureDebug(debug =>
{
    // debug.Kind, debug.Reason, debug.Path, debug.Message, debug.Error, debug.Place, debug.Cleared
}));
```

| Kind | When it fires | What it carries |
| --- | --- | --- |
| `ParseCacheHit` | `Parse` returns the lowered document already stored for that `version`. | `Path` is the version. |
| `ParseCacheMiss` | `Parse` lowers a version it has not stored. | `Path` is the version. |
| `RenderStarted` | A caller builds the tree, or leaves the tree that is already showing. | `Reason` is one or more of `FirstLoad`, `VersionChanged`, `VersionUnchanged`, `DataChanged`, `PageChanged`, `HandlersChanged`, `CallbackCompleted`, `CacheShown`, `LocalLiteral`, and `Invalidated`. |
| `RenderFailed` | A load or a render fails, including a failure that leaves the stored page on screen. | `Message` is the text. `Error` is the exception when one was thrown. `Path` is set only when the throw site has a node path. |
| `PositionRestored` | A stored scroll, focus, or carousel index is written onto an `id`. | `Path` is that `id`. `Place` is `Scroll`, `Focus`, or `Carousel`. |
| `LocalLiteralsCleared` | The bag is dropped. The place table drops at the same time. | `Cleared` is `Url`, `CachePolicy`, `Page`, or `Dispose`. |

`VersionUnchanged` does not build another tree. A missing `PositionRestored` after `VersionChanged` means that `id` was not in the new tree. `Failed` stays the string the view shows. The callback receives the exception.

`CacheShown` is the fresh stored body drawn before the fetch. A `CacheFirst` fetch that keeps that page emits `RenderFailed` and leaves the phase `Rendered`.

The sample calls `ConfigureDebug` in a debug build and writes one line per event. The line names the kind and the fields that event set. The template writes the event in a debug build. The template cache policy is `CacheFirst`, and its token map starts empty.

## ConfigureDocumentValidator

The hook runs after `Parse` and before the page is drawn. It receives the raw JSON, the parsed document, and the call's cancellation token. It returns `bool` or `ValueTask<bool>`. `false` is `Failed` with `The document was rejected.` and nothing is drawn. A later call replaces the earlier one. When the hook is absent, load and render are unchanged.

`Load` checks a fetched body and a stored body. `Forge.Parse` and `Forge.Render` do not call the hook.

The template registers the hook and accepts every document. The sample signs each document with ECDSA P-256 over the SHA-256 of that JSON, and the app rejects a body that does not verify. `Parse` does not read the signature.

## Tokens

`token` names a literal the app resolves when the node renders. The document stores the name. `Parse` keeps the opcode, so one document serves both appearances. `ConfigureTokens` passes an empty map. The comparer is ordinal. The callback returns that map. `Render` reads the name from it and converts that literal with the property's converter. A color, a size, or a radius is that literal. A missing name fails `Render`. Replacing the map and rendering again uses the new literal. The names are not read from the data document.

```csharp
builder.UseReactorForge(forge => forge.ConfigureTokens(dict =>
{
    dict["color.ink"] = "#1C1C1E";
    dict["type.body"] = "17";
    return dict;
}));
```

```csharp
ForgeDsl.Label(ForgeDsl.Path("title"))
    .TextColor(ForgeDsl.Token("color.ink"))
    .FontSize(ForgeDsl.Token("type.body"));
```

## Errors

`Check` and `Parse` share one set of messages. The message starts with the node path, for example `pages.home.children[2].properties.fontSize: Unknown property 'fontSizee' on 'label'.`

- A document with no pages throws `FormatException`.
- A payload that is not a JSON object throws `JsonException`.
- A custom name that is not camelCase, or that collides with a generated property, throws `FormatException`. The path starts with `custom`, for example `pages.home.custom.fontSize`.

`Check` and `Parse` also throw `FormatException` when a `state` key is not an identifier, or when those literals are over 4 KB. A `state` value that is not a string, a number, or a bool fails `Parse`. An expression there says `Screen state holds literals.`

`Render` throws `FormatException` for:

- A row that matches no case, or a null item.
- A key that is not a string, or a duplicate key.
- A missing token.
- A `set` or an entry write whose value is not a string, a number, or a bool.
- A `set` key or an entry id that is not an identifier.
- Local literals over 4 KB. The message is `The local literals are over 4 KB.`

The case and key messages name the items path.

`Load` turns these into `Failed`:

- `HttpRequestException` and `TaskCanceledException`.
- `JsonException`, `FormatException`, and `InvalidOperationException`.
- An empty page, with the message `The page is empty.`

A cancelled load throws `OperationCanceledException`.

These throw `InvalidOperationException` when the action runs:

- A navigate or a back action with no navigation handler.
- A popup or a named intent with no `OnIntent` handler.
- A submit with no `Forge.Submit` handler.

`set` still writes the screen state.
