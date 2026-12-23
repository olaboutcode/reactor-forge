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

Each case below is the order the pieces run together. Policies are in the [table](#caching) above. Failures are in [Errors](#errors). Expressions stay inside the [expressiveness ceiling](architecture.md#expressiveness-ceiling). [ConfigureDebug](#configuredebug) reports the reason on `RenderStarted`. The callback is off until the app sets it.

`Parse` keeps the lowered document for one `version`. `Render` walks the page, evaluates every formula, and builds a new tree. `BindMotion` runs on that build and does not start playback. `ForgeMotion.OnBind` receives the player. While the phase is `Rendered`, the view's own render calls `Show` again with `Invalidated` and builds another tree from the structure already held, the current data, and the current bag.

### 1. First load (cold, no cache)

**Trigger.** The view mounts with a `Url`, and the store has no fresh body for that scope and URL.

**Order.**

1. The phase starts at `Loading`.
2. A data callback is awaited, and the phase stays `Loading`. A null result is an empty object. A node already in hand is used as it is. Omitted data is an empty object.
3. `CacheFirst` looks for a fresh stored body the validator accepts. A cold load has none, so nothing is drawn yet. `None` does not read the store.
4. `Load` fetches the structure.
5. `Parse` lowers that `version` and keeps the opcodes and the packed properties. The reason is `ParseCacheMiss`.
6. The validator runs. `false` is `Failed` with `The document was rejected.` and nothing is drawn.
7. `Show` runs with `FirstLoad`. `Render` builds the page from the page's initial literals and binds each motion. Playback stays stopped. The place table is empty.

**Preserved / reset.** The bag, the places, and the players start empty.

**What the user sees.** The loading view, then the page. A blank URL or a rejected body is the failed view.

### 2. Same version, new data document

**Trigger.** `Data` changes to a new node, and the structure already loaded has the same `version`.

**Order.**

1. The view does not call `Load`. The host does not fetch.
2. `Show` runs with `DataChanged`.
3. `Parse` reads the `version` string and returns the lowered document it already stored. The reason is `ParseCacheHit`. The payload is not lowered again.
4. `Render` walks every node, evaluates every formula against the new data, and builds a new tree. Motion binds again and stays stopped. Scroll, focus, and carousel index are written onto a node that still has the same `id`. The reason for that write is `PositionRestored`.
5. The view's own render then calls `Show` with `Invalidated` and builds the tree once more. `Parse` is a hit again.

`VersionUnchanged` is a different path. It is the later fetch whose `version` matches a body already drawn from cache, and that path returns before `Show`.

**Preserved / reset.** The page bag stays. The structure store is left as it is. The previous tree is not updated in place. Its label still shows the previous data.

**What the user sees.** The same layout, with the new data values.

### 3. Version change with stable ids

**Trigger.** A fetch returns a new `version` for the open page.

**Order.**

1. `Parse` stores the new lowered document. The reason is `ParseCacheMiss`.
2. The validator runs on that body.
3. `Show` runs with `VersionChanged`. `Render` builds the new tree and binds motion again. Playback stays stopped.
4. A node that still has the same `id` gets its scroll, focus, or carousel index back. The reason is `PositionRestored`. A changed `id` has no stored place.
5. The [policy](#caching) writes the body when that policy stores one.

**Preserved / reset.** The bag follows the page name, not the `version`. A version change keeps it: a key the user already wrote stays, even when the new document's initial `state` differs. An entry `id` the bag does not hold is seeded from its value. A new page name builds a new bag from that page's initial literals and reports `LocalLiteralsCleared` with `Page`. A new url and disposing the view also drop the bag.

**What the user sees.** The new layout, with those places restored.

A new `version` and a new data document both build a tree, so both bind motion again and leave playback stopped. `OnBind` receives that new player. A fetch whose `version` matches the tree already shown does not bind again, so a player the host already started keeps running. The extra `Invalidated` build after a data change binds again and leaves playback stopped. See [Motion](motion.md).

### 4. Local literal update

**Trigger.** A `Set` action runs, or an `entry` with an `id` changes.

**Order.**

1. The write goes into the page bag. The structure, the data document, and the `version` stay. There is no fetch and no `Parse`.
2. `Set` invalidates the view. The next `Show` reports `LocalLiteral`, walks the page, and binds motion again. Playback stays stopped. A node that reads `state.<key>` gets the new literal.
3. An `entry` invalidates the view only when another node reads that key. An edit no other node reads leaves the tree and the player in place.

**Preserved / reset.** The bag keeps the new literal. The structure store is left as it is.

**What the user sees.** Nodes that read `state.<key>` show the new literal. An entry no other node reads keeps the typed text on that control. A value outside the bag rules fails. See [Errors](#errors).

### 5. Async data callback and `CacheFirst`

**Trigger.** `Data` is a callback and `Cache` is `CacheFirst`.

**Order.**

1. The phase stays `Loading` until the callback returns. The stored body is not drawn during that wait. A null result is an empty object.
2. A fresh stored body the validator accepts is drawn next. `Show` runs with `CacheShown`, and the phase becomes `Rendered`. That build uses the callback's data, the page bag, and binds motion, still stopped.
3. The fetch then runs with that same data.
4. The same `version` reports `VersionUnchanged` and leaves the tree `CacheShown` built.
5. A different `version` runs `Show` with `VersionChanged`, builds a new tree, and binds motion again, still stopped. A stable `id` gets its place back.
6. A failed or timed-out fetch leaves the stored page on screen, including an expired one, reports `RenderFailed`, and the phase stays `Rendered`.
7. No fresh stored body leaves the phase on `Loading` until the fetch finishes. That result is `FirstLoad`.

**Preserved / reset.** The bag for the page stays across the stored body and a later version of the same page. The other policies are in the [table](#caching).

**What the user sees.** Loading, then the stored page once the callback returns, then the fetched page when its `version` changed. A missing stored body stays on loading until the fetch finishes.

### 6. Version change while a data callback is in flight

**Trigger.** The data callback has not returned, and a newer structure would carry another `version`.

**Order.**

1. `Load` awaits the callback before it reads the cache or fetches. The newer structure waits.
2. A new callback, a new `Url`, or disposing the view cancels the callback and the load still running. A cancelled callback does not become `Failed`. Its node is dropped.
3. A new callback on a page that already has a structure does not fetch. When that callback returns, `Show` runs with `CallbackCompleted` on the structure already held. The version the cancelled load would have fetched is dropped. The bag stays.
4. A new `Url` reports `LocalLiteralsCleared` with `Url`, drops the bag, the places, and the loaded structure, sets `Loading`, and fetches only after its own callback returns.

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

### Reading a failure or a re-render

The hook stays off until the app sets it. A release build of the sample and the template leaves it off. The sample writes one debug line in a debug build: `Forge`, the kind, then the reason, path, place, cleared reason, message, and exception type that the event set. The template writes the event with `Debug.WriteLine`. The hook does not record the structure, the data document, or the literals. There is no counter and no telemetry export.

A re-render is `RenderStarted`. `Reason` names the [lifecycle](#lifecycle-scenarios) path. Several flags can be set on one call.

| Reason | What just happened |
| --- | --- |
| `FirstLoad` | The first tree after a fetch. |
| `CacheShown` | A fresh stored body, drawn before the fetch. |
| `VersionChanged` | A new `version` replaced the tree. |
| `VersionUnchanged` | The fetch matched the tree already shown. That path builds no tree. |
| `DataChanged` | A new data node. `Parse` reused the lowered document. |
| `PageChanged` | The page name changed. |
| `HandlersChanged` | `OnNavigation` or `OnIntent` was replaced. |
| `CallbackCompleted` | A data callback finished on a structure already held. |
| `LocalLiteral` | A `Set`, or an entry another node reads. |
| `Invalidated` | The view rendered again with no other reason. |

A failure is `RenderFailed`. `Message` is the text, and `Failed` on the view is that same string. `Error` is the exception when one was thrown. `Path` is a node path only when the throw site has one. A `Parse` or `Check` message already starts with the node path. The messages are in [Errors](#errors).

A failed fetch that keeps a stored page reports `RenderFailed` and leaves the phase `Rendered`. When that body is the one already drawn, the next event is `VersionUnchanged`. A rejected document is `RenderFailed` with `The document was rejected.` and the phase is `Failed`.

`ParseCacheHit` means that `version` was already lowered. `ParseCacheMiss` means `Parse` stored it. A data-only change is a hit, then `DataChanged`.

`PositionRestored` is a scroll, focus, or carousel index written onto an `id`. A missing event after `VersionChanged` means that `id` was not in the new tree.

`LocalLiteralsCleared` means the bag and the place table were dropped. `Cleared` is `Url`, `CachePolicy`, `Page`, or `Dispose`. The event is skipped when neither table exists.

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
