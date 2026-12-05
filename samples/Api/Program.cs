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
    () => ForgeDsl.Page(
        ForgeDsl
        .Label("document.title")
        .Center())
    ).WithName("GetForge");

app.Run();
