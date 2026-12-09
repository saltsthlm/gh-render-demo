var builder = WebApplication.CreateBuilder(args);

// Render tells the app which port to listen on through the PORT variable.
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

app.MapGet("/api/hello", () =>
{
    var message =
        Environment.GetEnvironmentVariable("HELLO_MESSAGE") ?? "(HELLO_MESSAGE is not set)";
    return Results.Ok(new { greeting = "Hello!", helloMessage = message });
});

app.Run();
