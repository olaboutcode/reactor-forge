using ReactorForge.DSL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet(
    "/forge",
    () => ForgeDsl.Document("2026-12-04.1")
        .Define("title", ForgeDsl.Label("document.title").Center())
        .Screen("home", ForgeDsl.Page(ForgeDsl.Use("title"))))
    .WithName("GetForge");

app.Run();
