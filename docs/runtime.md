# Runtime

`Forge.Parse` reads the JSON. `Forge.Render` walks one page and returns a `VisualNode`. `UseReactorForge` registers one `IForgeService`. `ForgeView` injects that service, loads `Url`, and stores the phase.

## ForgeView and ForgeService

`ForgeService` is the implementation. `Render` returns the page in JSON the caller already has. It also accepts a callback that returns the data document, and that node is not drawn. `Load` fetches the structure from a URL and returns the structure JSON, the lowered document, and the title. `ForgeView` renders that document. An omitted data node is an empty object on that render.

A load builds the tree on the UI thread. A callback refresh and a cache paint do too. A host with no dispatcher runs that build inline. A load that is no longer current does not publish and does not report the title.

The service creates an `HttpClient` with a timeout of 10 seconds. `ConfigureClient` replaces that client, or sets the base address and the default headers. The service does not dispose the client.

The service does not keep the data or the phase, and it does not build a visual. `ForgeView` keeps the screen state for the current page, and a later render uses that bag. A new version of that page merges into the bag. Changing `Page` builds a new bag. A new url drops it. Disposing the view drops it. Forge does not cache or persist that bag.

Set `Url`, `Data`, `DataKey`, `Page`, and `Cache`.

- `OnNavigation` receives a request to show a page, open a url, or go back.
- `OnIntent` receives a popup or a named intent.
- `OnTitle` receives the page title, or null when the phase is not `Rendered`.
- `Loading`, `Rendered`, and `Failed` are optional views.
- A blank url fails with `A document URL is required.`

`Data` accepts a node or a callback.

- The view stays on `Loading` until the callback completes.
- A new `DataKey`, and a new `Url`, cancel the one still running. A new delegate with the same key does not cancel and does not reload. A missing key does not reload when the delegate changes.
- A cancelled callback does not become `Failed`. Any other exception from the callback becomes `Failed`. A later `Data` node, a new `DataKey`, and `Refresh` leave that phase.
- With no structure yet, that node or key starts a load. A structure already held renders the new `Data` node with `DataChanged` and does not fetch. A new `DataKey` on that failed page starts a load.
- `Refresh` cancels the load still running and fetches. The rendered tree stays until that load publishes. A failed message stays until that publish. A second failure replaces the message.
- A callback that returns null renders against an empty object.

The view renders again when `Data`, `Page`, `OnNavigation`, or `OnIntent` changes and a structure is already loaded. A new `DataKey` for that page renders again and keeps the screen state. A new delegate with the same key does not.

The call shapes are in the [reference](reference.md#forgeservice) and [ForgeView](reference.md#forgeview).

## Caching

Two stores, and they hold different things.

`Forge.Parse` keeps the lowered document while something still holds that `version`. The cache holds the opcodes and the packed properties. The same version returns that document and does not read the JSON again. A document nobody holds can be collected. Screen state is not part of it.

`ConfigureCache` keeps the structure JSON for a scope and a URL. `ForgeFileCacheStore` also keeps one lowered file beside that JSON. A custom store keeps only the JSON it writes. The data document and the screen state stay out of that store. `Policy`, `Scope`, and `Store` return the same `ForgeCache`. A later `ConfigureCache` call replaces the earlier one.

| Policy | What it does |
|---|---|
| `None` | Fetches and leaves the store unread. This is the start. |
| `NetworkFirst` | Fetches, writes a body that parses and is accepted, and renders a fresh stored body when the request fails or times out. |
| `CacheFirst` | Renders a fresh stored body before the request returns, then fetches. The view updates when `version` changes. A data node that arrives during the fetch is drawn when the fetch finishes. |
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

`Parse` keeps a lowered document while something holds that `version`. One update builds the tree once. A data-only update reuses each unchanged node. A new version builds a new tree. A list keeps a row whose content did not change, and it does not clear the item list. A row is rebuilt when a state key it or its cases read has changed, when the version changes, and when the navigation handlers change. An unchanged node is the same `VisualNode` and is not bound again. A rebuilt node binds motion and leaves playback stopped. A reused child still satisfies a parent target. `OnBind` receives the player. A later render with no new input does not build again. [ConfigureDebug](#configuredebug) reports the reason. Policies are in the [table](#caching). Failures are in [Errors](#errors).

### 1. First load (cold, no cache)

- The view mounts with a `Url` and no fresh stored body. The phase is `Loading`.
- A data callback is awaited first. A null result, or omitted data, is an empty object. A node already in hand is used.
- `None` does not read the store. `Load` fetches. `Parse` is a `ParseCacheMiss`.
- The validator runs. `false` is `Failed` with `The document was rejected.` and draws nothing.
- `Show` is `FirstLoad`. The bag and the place table start empty.
- The user sees loading, then the page. A blank URL is the failed view.

### 2. Same version, new data document

- `Data` is a new node and the loaded structure has the same `version`. There is no fetch.
- The view already holds the lowered document, so this path does not call `Parse`.
- `Show` is `DataChanged`, once. A node whose values and children are unchanged is the same `VisualNode`. A node that changed is built again. Places on the same `id` are `PositionRestored`. The bag stays.
- A reused node is not bound again, so a player already started keeps running. A rebuilt node binds and stays stopped. A reused child still satisfies a parent target.
- A later render with no new input returns that tree and does not start another render.
- The user sees the same layout with the new values.
- `VersionUnchanged` is the later fetch that matches a body already drawn from cache. That path returns before `Show`.

### 3. Version change with stable ids

- A fetch returns a new `version`. `Parse` is a `ParseCacheMiss`. The validator runs. `Show` is `VersionChanged`. The new version builds a new tree.
- The same `id` gets its scroll, focus, or carousel index back (`PositionRestored`). A changed `id` does not.
- The [policy](#caching) stores the body when that policy stores one. The user sees the new layout with those places restored.
- A new version of the same page merges into the bag. The merge does not run triggers. The type map and the trigger map become the new page. A key in the new `state` keeps the value already in the bag when the new type is absent or the held value matches that type, even when the new initial value differs. A held value that does not match the new type is replaced with the new initial value, and so is a key the bag does not hold. A key the previous page declared and the new page omits is removed. A key the page never declared stays. An entry `id` is one of those keys, and seeding still fills an id the bag does not hold. A trigger added by the new page runs on the next write of its key. A new page name, a new url, and disposing the view drop the bag.
- A new version binds motion again and leaves it stopped. `OnBind` receives the new player. A data change binds only the nodes that were built again. A reused node keeps the player that is already running. `VersionUnchanged` does not bind again. See [Motion](motion.md).

### 4. Local literal update

- `Set`, or an `entry` with an `id`, writes the bag. There is no fetch and no `Parse`.
- `Set` renders with `LocalLiteral`. An entry renders only when another node reads that key.
- An edit no other node reads leaves the tree and the player. The typed text stays on the control.
- A list whose rows do not read that key stays the same visual. The nodes that read it are built again.
- Nodes that read `state.<key>` show the new literal. A value outside the bag rules fails. See [Errors](#errors).

### 5. Async data callback and `CacheFirst`

- The phase stays `Loading` until the callback returns. The stored body is not drawn during that wait. A null result is an empty object.
- A fresh body the validator accepts is then `CacheShown`, using that data and the page bag. The fetch uses the same data.
- When the data did not change, the same `version` is `VersionUnchanged` and leaves that tree. A new `version` is `VersionChanged` and restores a stable `id`.
- A data node that arrives during the fetch is drawn when the fetch finishes. The same `version` uses the stored body. A new `version` uses the fetched body. The reason is `DataChanged`.
- A failed or timed-out fetch leaves the stored page up, including an expired one, reports `RenderFailed`, and stays `Rendered`. A data node that arrived during that fetch is the node on screen.
- No fresh body stays on `Loading` until the fetch, then `FirstLoad`. The bag stays for the same page. The other policies are in the [table](#caching).

### 6. Version change while a data callback is in flight

- `Load` waits for the callback before it reads the cache or fetches.
- A new `DataKey`, a new `Url`, or disposing the view cancels that load. A cancelled callback is not `Failed`, and its node is dropped. A new delegate with the same key does not cancel and does not reload. A missing key does not reload when the delegate changes.
- A new `DataKey` on a page that already has a structure does not fetch. When it returns, `Show` is `CallbackCompleted` on the structure already held. The cancelled version is dropped. The bag stays. With no structure, the new key starts a load.
- A new `Url` clears the bag, the places, and the structure, sets `Loading`, and fetches after its own callback.
- The user sees loading, or the page already shown, until the current callback returns.

## ConfigureDebug

`ConfigureDebug` sets one callback. It is off until the app sets it. A later call replaces it. A null callback builds no event. The sample writes one debug line: `Forge`, the kind, then the reason, path, place, cleared reason, message, and exception type the event set. The template writes the event. A release build of either leaves the hook off. The hook does not record the structure, the data, or the literals. There is no counter. A host that wants a count tallies the events.

```csharp
builder.UseReactorForge(forge => forge.ConfigureDebug(debug =>
{
    // debug.Kind, debug.Reason, debug.Path, debug.Message, debug.Error, debug.Place, debug.Cleared
}));
```

| Kind | When it fires | What it carries |
| --- | --- | --- |
| `ParseCacheHit` | `Parse` returns the lowered document something still holds for that `version`. | `Path` is the version. |
| `ParseCacheMiss` | `Parse` lowers a version nothing holds. | `Path` is the version. |
| `RenderStarted` | A caller builds the tree, or leaves the tree that is already showing. | `Reason` is one or more of `FirstLoad`, `VersionChanged`, `VersionUnchanged`, `DataChanged`, `PageChanged`, `HandlersChanged`, `CallbackCompleted`, `CacheShown`, `LocalLiteral`, and `Invalidated`. |
| `RenderFailed` | A load or a render fails, including a failure that leaves the stored page on screen. | `Message` is the text. `Error` is the exception when one was thrown. `Path` is set only when the throw site has a node path. |
| `PositionRestored` | A stored scroll, focus, or carousel index is written onto an `id`. | `Path` is that `id`. `Place` is `Scroll`, `Focus`, or `Carousel`. |
| `LocalLiteralsCleared` | The bag is dropped. The place table drops at the same time. | `Cleared` is `Url`, `CachePolicy`, `Page`, or `Dispose`. |

### Reading a failure or a re-render

A re-render is `RenderStarted`. `Reason` is the [lifecycle](#lifecycle-scenarios) path, and several flags can combine. `VersionUnchanged` builds no tree.

A failure is `RenderFailed`. `Message` is the text `Failed` shows. `Error` is the exception when one was thrown. `Path` is set only when the throw site has a node path. A `Parse` or `Check` message already starts with that path. The messages are in [Errors](#errors).

- A failed fetch that keeps a stored page reports `RenderFailed` and stays `Rendered`. When that body is already drawn and the data is unchanged, the next event is `VersionUnchanged`. A data node that arrived during the fetch is `DataChanged` on that stored page.
- A rejected document is `The document was rejected.` and the phase is `Failed`.
- A data-only change is `DataChanged`. The view does not parse a version it already holds. A later render with no new input does not report `RenderStarted`.
- A missing `PositionRestored` after `VersionChanged` means that `id` was not in the new tree.
- `LocalLiteralsCleared` is skipped when no bag and no place table exist.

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

`Check` and `Parse` also throw `FormatException` when a `state` key is not an identifier, or when those literals are over 4 KB. A `state` value that is not a string, a number, or a bool fails `Parse`. An expression there says `Screen state holds literals.` A declared type that is not `string`, `number`, or `bool` fails, and so does a value of another type. The message is `'count' is a number.` A trigger that is not `set`, `toggle`, or `increment` fails with `A trigger stays in the document.`

A node named `state` whose value is a path is a switch. `Check` rejects a missing case, a repeated case, a branch that sets `when`, and a default that is not last. `Parse` rewrites that node to a `vStack` of `when` nodes.

`Render` throws `FormatException` for:

- A row that matches no case, or a null item.
- A key that is not a string, or a duplicate key.
- A missing token.
- A `set`, a `toggle`, an `increment`, or an entry write whose value is not a string, a number, or a bool.
- A `set` key or an entry id that is not an identifier.
- A write that does not match the key's type. The message is `'count' is a number.`
- A `toggle` of a value that is not a bool. The message is `'open' is not a bool.`
- An `increment` of a value that is not a number. The message is `'count' is not a number.`
- Local literals over 4 KB. The message is `The local literals are over 4 KB.`

The case and key messages name the items path, or `items` when the list walks an expression.

`Load` turns these into `Failed`:

- `HttpRequestException` and `TaskCanceledException`.
- `JsonException`, `FormatException`, and `InvalidOperationException`. An unknown page is that failure, with `No page is named '<name>'.`

An empty page is `Failed` on the view, with the message `The page is empty.`

A cancelled load throws `OperationCanceledException`.

These throw `InvalidOperationException` when the action runs:

- A navigate or a back action with no navigation handler.
- A popup or a named intent with no `OnIntent` handler.
- A submit with no `Forge.Submit` handler.

`set`, `toggle`, and `increment` still write the screen state.
