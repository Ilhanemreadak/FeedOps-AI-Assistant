using FeedOps.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeedOps.Api.Controllers;

[ApiController]
[Route("api/inventory")]
public class InventoryController(InventoryAnalysisService service) : ControllerBase
{
    [HttpGet("critical")]
    public IActionResult GetCritical() => Ok(service.GetCritical());
}
