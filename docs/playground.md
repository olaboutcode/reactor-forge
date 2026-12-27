# Playground

`ReactorForge.WebPlayground` stores a document in memory and serves a page that saves it.

```bash
dotnet run --project src/ReactorForge.WebPlayground
```

The page is [http://localhost:5090](http://localhost:5090). The document text area and the optional data text area are JSON. The first Save sends `POST /playground` and shows the share URL. A later Save sends `PUT /playground/{id}` for that same id.

`GET /playground/{id}` returns the document and the data when one was stored. An unknown id is 404. A successful replace pushes this event on `GET /playground/{id}/events`:

```text
event: changed
data: {}

```

The store dies when the process stops. The MAUI preview that loads this URL is a later change.
