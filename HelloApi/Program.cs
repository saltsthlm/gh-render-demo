var builder = WebApplication.CreateBuilder(args);

// Render tells the app which port to listen on through the PORT variable.
var port = builder.Configuration["PORT"] ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();
