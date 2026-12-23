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

- The bag starts from the page's initial `State` values. `Set` writes one key. An `entry` id stores what the user types.
- A value is a string, a number, or a bool. A key is one identifier. The bag stays at or under 4 KB.
- A new page builds a new bag. Disposing the view drops it.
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
    View->>Parse: same JSON
    Note over Parse: known version returns the lowered document
    Parse-->>View: document
    View->>Render: DataChanged
    Render-->>Host: new tree, motion bound and stopped
  else CacheFirst, fresh accepted body
    Cache-->>View: stored body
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
      Note over Parse: miss stores the lowered document
      Parse-->>View: document
      View->>Render: FirstLoad
      Render-->>Host: VisualNode
    end
  end
```

That picture is the short form. The full order is in [Lifecycle scenarios](runtime.md#lifecycle-scenarios).

The branches are a callback that is still running, a new data node on a structure already loaded, a fresh stored body and the fetch after it, and a cold fetch. A rejected body or a failed fetch with nothing stored is `Failed`. A failed fetch that keeps a stored page stays `Rendered`.

`ConfigureDocumentValidator` runs after `Parse` and before anything is drawn. `false` fails the load and draws nothing.

`ConfigureCache` stores the structure JSON. `Forge.Parse` stores the lowered document for one `version`. The data document and the screen state stay out of both stores. A new `version` replaces the open page and keeps the scroll offset, focus, and carousel index of a node that still has the same id. The page bag stays with the page name.

The cache policies, the validator, and the errors are in [runtime](runtime.md). Each load is walked in order in [Lifecycle scenarios](runtime.md#lifecycle-scenarios), from a cold start through a callback that is still running. `ConfigureDebug` is how a host tells those paths apart. A re-render is `RenderStarted` and its reason. A failure is `RenderFailed`, and `Failed` on the view is that message.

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

> Reactor.Forge expressions are intentionally limited (`if`, comparisons, arithmetic, `format`, `token`, and the rest of the opcode list).
>
> There are no loops or custom functions.
>
> When you need aggregation, grouping, or multi-step logic, compute it on the server and put the result in the data document, or handle it in a custom component.

The opcode list is in [document model](document-model.md). The full reference is [reference](reference.md).
