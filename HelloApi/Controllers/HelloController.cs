using Microsoft.AspNetCore.Mvc;

namespace HelloApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HelloController(IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    public ActionResult<HelloResponse> Get()
    {
        // Environment variables are a configuration source, so this reads
        // the HELLO_MESSAGE environment variable (and appsettings.json, if
        // it ever contains that key).
        var message = configuration["HELLO_MESSAGE"] ?? "(HELLO_MESSAGE is not set)";

        return Ok(new HelloResponse("Hello 1!", message));
    }
}

public record HelloResponse(string Greeting, string HelloMessage);
