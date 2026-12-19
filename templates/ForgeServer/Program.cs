using ReactorForge.DSL;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/forge", () => ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Lit("Hello"))));

app.Run("http://localhost:5080");
