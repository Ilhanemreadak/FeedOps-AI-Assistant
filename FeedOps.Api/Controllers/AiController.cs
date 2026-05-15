using FeedOps.Api.Models;
using FeedOps.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeedOps.Api.Controllers;

[ApiController]
[Route("api/ai")]
public class AiController(AiRoutingService routing, OllamaService ollama, IConfiguration config) : ControllerBase
{
    [HttpGet("status")]
    public async Task<IActionResult> Status()
    {
        var available = await ollama.IsAvailableAsync();
        return Ok(new
        {
            ollamaAvailable = available,
            model = config["Ollama:Model"] ?? "llama3.1",
            baseUrl = config["Ollama:BaseUrl"] ?? "http://localhost:11434"
        });
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] AiAskRequest request)
    {
        var result = await routing.HandleAsync(request.Question);
        return Ok(result);
    }
}
