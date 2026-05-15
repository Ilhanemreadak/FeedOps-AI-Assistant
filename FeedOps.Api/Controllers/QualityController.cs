using FeedOps.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeedOps.Api.Controllers;

[ApiController]
[Route("api/quality")]
public class QualityController(QualityAnalysisService service) : ControllerBase
{
    [HttpGet("warnings")]
    public IActionResult GetWarnings() => Ok(service.GetWarnings());
}
