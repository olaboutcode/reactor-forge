# Reactor.Forge plan

Server-driven UI for MauiReactor. This file is a placeholder. The design is not written yet.

`Reactor.Forge.DSL` is the C# API the server uses to build the component tree. `ReactorForge` is the MAUI client: Parse, Bind, and Render. Version is `0.1.0-alpha.1` for each package. The component vocabulary is not defined yet.

`samples/Api` is the ASP.NET host used to try documents locally. It references the DSL. It does not reference the MAUI client.
