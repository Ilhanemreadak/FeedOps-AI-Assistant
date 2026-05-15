using FeedOps.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeedOps.Api.Controllers;

[ApiController]
[Route("api/shipment")]
public class ShipmentController(ShipmentAnalysisService service) : ControllerBase
{
    [HttpGet("delays")]
    public IActionResult GetDelays() => Ok(service.GetDelays());
}
