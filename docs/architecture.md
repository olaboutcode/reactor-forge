# Architecture

Reactor.Forge sends a document from the server and renders it in a MauiReactor app. The server and the app share the document package. They do not share a UI stack.

## Packages

```mermaid
flowchart LR
  subgraph server [Server]
    DSL[Reactor.Forge.DSL]
    MotionDSL[Reactor.Forge.Motion.DSL]
  end
  subgraph shared [Shared]
    Doc[Reactor.Forge.Document]
  end
  subgraph app [App]
    Client[Reactor.Forge]
    Motion[Reactor.Forge.Motion]
  end
  DSL --> Doc
  MotionDSL --> Doc
  Client --> Doc
  Motion --> Client
  Motion --> MotionDSL
  Motion --> RM[Reactor.Motion]
```

`Reactor.Forge.Document` is the JSON shape. It references neither MAUI nor the builder.

`Reactor.Forge.DSL` is the server builder, `ForgeDsl`. It references the document package and does not reference MAUI or MauiReactor.

`Reactor.Forge` is the client. `Forge` parses and renders. `ForgeView` loads a page. The client references the document package and does not reference the DSL.

`Reactor.Forge.Motion.DSL` records a Reactor.Motion recipe on the server. `Reactor.Forge.Motion` plays that recipe in the app through the `Reactor.Motion` package. Both are optional. A document with no motion leaves them out.

JSON is the payload. The host sends the document. The app does not compile the server project.

## Server and client

The server fills nodes and returns JSON. `ForgeDsl.Check` can reject a document before that response is written. The server does not render.

The app parses the JSON, checks it when a validator is registered, and renders one page into a `VisualNode`. It registers the MauiReactor primitives, any component the app invented, and the token map. It owns the `HttpClient`, the document cache, and the screen the user is looking at.

Motion follows the same split. The server records the recipe. The app replays it after the children exist. Binding a player does not start playback.

## Document, data, and local literals

Three JSON values meet at render.

The structure document is the layout. It holds node names, paths, presentation literals, and properties. `Label(Path("title"))` stores the path `title`. `Lit("Open")` stores the characters Open. A color, a size, and a radius belong in `properties`. The structure carries no domain sentence such as a prayer title.

The data document holds those domain values. The app passes it to `ForgeView` or to `Render`. Paths read it. Inside a row, a path reads that row.

Forge keeps only a small per-page bag of literals for purely local values. It is not a state manager.

- The bag starts from the page's initial `State` values. `Set` writes one key. `Toggle` flips a bool. `Increment` adds a number. An `entry` id stores what the user types.
- A value is a string, a number, or a bool. A key is one identifier. `State` records the type from that value. The bag stays at or under 4 KB.
- A trigger on a key runs one `set`, `toggle`, or `increment` when that key changes. It stays in the document.
- A new page builds a new bag. A new version of that page merges the bag and does not run triggers. Disposing the view drops it.
- The bag is not the data document, and it is not part of the structure cache. Forge does not persist it. Domain values stay in the data document. A field can change while the structure stays put.

## Request, cache, parse, render

```mermaid
sequenceDiagram
  participant Host
  participant View as ForgeView
  participant Cache
  participant Parse as Forge.Parse
  participant Render as Forge.Render
  Host->>View: Url, Data, Page
  alt Data callback still running
    Note over View: phase stays Loading
  else new Data, structure already loaded
    Note over View: the held document, no Parse
    View->>Render: DataChanged, once
    Render-->>Host: unchanged nodes are reused
  else CacheFirst, fresh accepted body
    Cache-->>View: stored body
    Note over View: file store reads the lowered file when it matches, otherwise Parse
    View->>Parse: JSON
    Parse-->>View: document
    View->>Render: CacheShown
    Render-->>Host: VisualNode
    View->>Cache: fetch
    alt fetch fails
      Note over View: RenderFailed, phase stays Rendered
    else same version
      Note over View: VersionUnchanged, Render is skipped
    else new version
      View->>Parse: JSON
      Parse-->>View: document
      View->>Render: VersionChanged
      Render-->>Host: new tree, motion bound and stopped
    end
  else cold fetch
    View->>Cache: fetch
    alt blank URL, rejected body, or a failure with nothing stored
      View-->>Host: Failed
    else first body
      Cache-->>View: JSON
      View->>Parse: JSON
      Note over Parse: miss keeps the lowered document while it is held
      Parse-->>View: document
      View->>Render: FirstLoad
      Render-->>Host: VisualNode
    end
  end
```

That picture is the short form. A data-only update reuses each unchanged node. A new version builds a new tree. The full order is in [Lifecycle scenarios](runtime.md#lifecycle-scenarios).

`ConfigureDocumentValidator` runs after `Parse` and before anything is drawn. `false` fails the load and draws nothing.

`ConfigureCache` stores the structure JSON. `ForgeFileCacheStore` also keeps one lowered file per URL. A custom store keeps only the JSON it writes. `Forge.Parse` returns the lowered document while something still holds that `version`. The data document and the screen state stay out of both stores. A new `version` replaces the open page, merges the page bag, and keeps the scroll offset, focus, and carousel index of a node that still has the same id.

The cache policies, the validator, and the errors are in [runtime](runtime.md). `ConfigureDebug` reads a re-render from `RenderStarted` and a failure from `RenderFailed`.

## What the host owns

The app owns every page and the back stack.

- A navigation button calls `OnNavigation` with a page name, a resolved url, or back. The view does not push, pop, or load that url.
- A popup and a named intent call `OnIntent`. The view does not open the popup and does not perform the call.
- The host also owns the shell, the window, the title bar, the flyout, and the browser.
- `graphicsView`, `webView`, and `hybridWebView` are not catalog primitives.
- Edge swipe, drag, pinch, scrubbing, audio, lock screen, auth, and payment stay in the app.

The page title on the document is text for a page the host already has. `OnTitle` reports it. The host applies it.

Screen state is the small bag for the current page. Accounts, the navigation stack, and anything that must survive as app state stay in the host.

### Expressiveness ceiling

> Reactor.Forge expressions are a fixed opcode list. `filter`, `map`, `count`, `sum`, `min`, and `max` walk an array and stop at 1000 elements.
>
> There is no loop and no user-defined function.
>
> Grouping and multi-step logic stay on the server, or in a custom component. A walk past 1000 elements fails render.

The opcode list is in [document model](document-model.md). The full reference is [reference](reference.md).
