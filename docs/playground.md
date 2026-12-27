# Playground

The host stores a document in memory. The MAUI app renders that document with `ForgeView`.

## Host

```bash
dotnet run --project src/ReactorForge.WebPlayground
```

The page is [http://localhost:5090](http://localhost:5090). The document text area is a C# snippet that returns a document. The data text area is JSON.

The document field starts as `ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Lit("Hello")));`.

- Validate posts the snippet as `text/plain` to `POST /playground/compile`. That compiles it the way the CLI compiles a `.cs` snippet and stores nothing. A snippet that does not compile returns 400 and the compiler message. A snippet that returns no document returns 400 and `The snippet did not return a document.`
- Validate then posts the compiled document to `POST /playground/check`. That runs `ForgeDsl.Check` and stores nothing. A valid document returns 200, and the page says the document is valid. An invalid document returns 400 and the check message. The page shows that message.
- A snippet that does not compile is not saved. A document that fails the check can still be saved. The preview shows the parse error.
- The first Save compiles the snippet and sends `POST /playground` with the document JSON. The page shows the share URL and a QR code for it. A later Save sends `PUT /playground/{id}` for that same id, and the host pushes `changed`. The store keeps the document, not the source.

`GET /playground/{id}` returns the document and the data when one was stored. An unknown id is 404. A successful replace pushes this event on `GET /playground/{id}/events`:

```text
event: changed
data: {}

```

The event is a wake-up. The preview reads the document from `GET /playground/{id}`. The store dies when the process stops.

## Preview

`ReactorForge.MauiPlayground` is the app. Application id `com.olaboutcode.reactorforge.playground`. It references `Reactor.Forge` and does not reference the DSL.

```bash
dotnet build src/ReactorForge.MauiPlayground/ReactorForge.MauiPlayground.csproj -c Release -f net11.0
```

Run the host, save a document, then run the app and open the share URL.

- The page has a share URL field, Open, Scan, and Reload.
- Open fetches `GET /playground/{id}`.
- `Forge.Parse` reads the document. A failure shows that message and leaves the view that is already open.
- A success shows `ForgeView` and passes the stored data.
- Scan takes a photo of a QR code, puts that text in the field, and opens it.
- While a preview is open, the app reads `GET /playground/{id}/events`. On `changed`, it fetches that document again and replaces the view.
- Reload fetches the open document again without waiting for an event.
- Android opens a share URL whose path starts with `/playground`. A URL the system delivers on iOS or Mac Catalyst opens the same field. Those platforms have no fixed site, so type the address when the system does not hand it over.
- `PlaygroundComponents.Register` runs at startup and registers no extra component.

A device reaches the host through an address on the LAN. `localhost` is the machine running the host. Bind the host on the network and use the machine address in the field:

```bash
dotnet run --project src/ReactorForge.WebPlayground --urls http://0.0.0.0:5090
```

The share URL then looks like `http://192.168.1.10:5090/playground/<id>`. The app allows cleartext HTTP so that address loads.

`ForgeDsl.Document()` sets `version` to the hash of the components and pages. `Forge.Parse` returns the document it already parsed while the preview still holds that version. A save that keeps the same structure draws that page again. Stored data still updates.
