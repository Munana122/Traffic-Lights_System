using Microsoft.AspNetCore.Mvc;
using Traffic_lights.Services;

namespace Traffic_lights.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrafficLightsController : ControllerBase
{
    private readonly TrafficLightService _svc;

    public TrafficLightsController(TrafficLightService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _svc.GetAllStatusesAsync());

    [HttpGet("intersection/{intersectionId}")]
    public async Task<IActionResult> GetByIntersection(int intersectionId)
    {
        var status = await _svc.GetStatusAsync(intersectionId);
        return status == null ? NotFound("Intersection not found.") : Ok(status);
    }

    [HttpGet("intersection/{intersectionId}/lights")]
    public async Task<IActionResult> GetLightsByIntersection(int intersectionId)
    {
        var lights = await _svc.GetLightsAtIntersectionAsync(intersectionId);
        return lights == null ? NotFound("Intersection not found.") : Ok(lights);
    }

    [HttpGet("district/{district}")]
    public async Task<IActionResult> GetByDistrict(string district)
        => Ok(await _svc.GetByDistrictAsync(district));
}
