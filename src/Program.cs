var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "GuitarShop: магазин электрогитар работает");

app.Run();
