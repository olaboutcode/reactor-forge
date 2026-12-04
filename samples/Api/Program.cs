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
        () => ForgeDsl.Component("page")
            .With(ForgeDsl.Component("label").Bind("text", "document.title")))
    .WithName("GetForge");

app.Run();
