using FeedOps.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeedOps.Api.Controllers;

[ApiController]
[Route("api/production")]
public class ProductionController(ProductionAnalysisService service) : ControllerBase
{
    [HttpGet("summary")]
    public IActionResult GetSummary() => Ok(service.GetSummary());
}
