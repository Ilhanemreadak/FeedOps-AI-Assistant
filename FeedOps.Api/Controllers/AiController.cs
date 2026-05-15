using FeedOps.Api.Models;
using FeedOps.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeedOps.Api.Controllers;

[ApiController]
[Route("api/ai")]
public class AiController(AiRoutingService routing) : ControllerBase
{
    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] AiAskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
            return BadRequest(new { error = "Soru boş olamaz." });

        var result = await routing.HandleAsync(request.Question);
        return Ok(result);
    }
}
