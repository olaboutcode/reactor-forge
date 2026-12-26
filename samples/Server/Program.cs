using Server.Forge;
using Server.Forge.CustomComponents;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseStaticFiles();
app.UseHttpsRedirection();
DocumentSeal.Use(app);

GetCatalogEndpoint.Map(app);
BadgeEndpoint.Map(app);
IndicatorEndpoint.Map(app);
GetNavigationEndpoint.Map(app);
GetCommandsEndpoint.Map(app);
GetExpressionsEndpoint.Map(app);
GetWhenEndpoint.Map(app);
GetTemplatesEndpoint.Map(app);
GetStateEndpoint.Map(app);
GetPropertiesEndpoint.Map(app);
GetUrlsEndpoint.Map(app);
GetFormsEndpoint.Map(app);
GetHelpersEndpoint.Map(app);
GetLayoutEndpoint.Map(app);
GetMotionEndpoint.Map(app);
GetAsyncEndpoint.Map(app);
GetKeepPositionEndpoint.Map(app);

app.Run();
