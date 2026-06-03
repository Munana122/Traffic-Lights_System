using Microsoft.AspNetCore.Mvc;
using Traffic_lights.Dto;
using Traffic_lights.Services;

namespace Traffic_lights.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RouteNavigationController : ControllerBase
    {
        private readonly RouteNavigationService _navigationService;

        public RouteNavigationController(RouteNavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        // POST: api/RouteNavigation/explore-path
        [HttpPost("explore-path")]
        public async Task<IActionResult> ExplorePathIntersections([FromBody] CheckRoutePathDto dto)
        {
            var intersectionsOnPath = await _navigationService.GetIntersectionsOnPathAsync(dto);
            return Ok(intersectionsOnPath);
        }
    }
}