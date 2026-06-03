using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Traffic_lights.Data;
using Traffic_lights.Models;
using DbRoute = Traffic_lights.Models.Route;

namespace Traffic_lights.Controllers
{
    public class RoutessController : ControllerBase
    {
        [ApiController]
        [Route("api/[controller]")]
        public class RoutesController : ControllerBase
        {
            private readonly AppDbContext _db;

            public RoutesController(AppDbContext db) => _db = db;


            [HttpPost("start")]
            public async Task<IActionResult> StartRoute([FromBody] StartRouteDto dto)
            {
                var driver = await _db.Drivers.FindAsync(dto.DriverId);
                if (driver == null) return NotFound("Driver not found.");

                var previousRoutes = await _db.Routes
                    .Where(r => r.DriverId == dto.DriverId && r.Status == "active")
                    .ToListAsync();
                previousRoutes.ForEach(r => r.Status = "cancelled");

                var route = new Traffic_lights.Models.Route
                {
                    DriverId = dto.DriverId,
                    StartLocation = dto.StartLocation,
                    Destination = dto.Destination,
                    StartLatitude = dto.StartLatitude,
                    StartLongitude = dto.StartLongitude,
                    DestLatitude = dto.DestLatitude,
                    DestLongitude = dto.DestLongitude,
                    Status = "active",
                    CreatedAt = DateTime.UtcNow
                };

                _db.Routes.Add(route);
                await _db.SaveChangesAsync();

                if (dto.IntersectionIds != null && dto.IntersectionIds.Any())
                {
                    for (int i = 0; i < dto.IntersectionIds.Count; i++)
                    {
                        _db.RouteIntersections.Add(new RouteIntersection
                        {
                            RouteId = route.RouteId,
                            IntersectionId = dto.IntersectionIds[i],
                            SequenceOrder = i + 1
                        });
                    }
                    await _db.SaveChangesAsync();
                }

                var intersectionStatuses = await GetRouteIntersectionStatuses(route.RouteId);

                return Ok(new
                {
                    RouteId = route.RouteId,
                    Message = "Route started successfully.",
                    Intersections = intersectionStatuses
                });
            }

            [HttpPost("end")]
            public async Task<IActionResult> EndRoute([FromBody] EndRouteDto dto)
            {
                var route = await _db.Routes
                    .FirstOrDefaultAsync(r => r.RouteId == dto.RouteId
                                           && r.Status == "active");

                if (route == null) return NotFound("Active route not found.");

                route.Status = dto.Completed ? "completed" : "cancelled";
                await _db.SaveChangesAsync();

                return Ok(new { message = dto.Completed ? "Trip completed." : "Route cancelled." });
            }


            [HttpGet("driver/{driverId}/status")]
            public async Task<IActionResult> GetDriverRouteStatus(int driverId)
            {
                var route = await _db.Routes
                    .FirstOrDefaultAsync(r => r.DriverId == driverId && r.Status == "active");

                if (route == null) return NotFound("No active route for this driver.");

                var statuses = await GetRouteIntersectionStatuses(route.RouteId);
                return Ok(new
                {
                    route.RouteId,
                    route.StartLocation,
                    route.Destination,
                    Intersections = statuses
                });
            }


            [HttpPost("location")]
            public async Task<IActionResult> UpdateLocation([FromBody] LocationUpdateDto dto)
            {
                var driver = await _db.Drivers.FindAsync(dto.DriverId);
                if (driver == null) return NotFound("Driver not found.");

                _db.LiveDriverLocations.Add(new LiveDriverLocation
                {
                    DriverId = dto.DriverId,
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude,
                    Speed = dto.Speed,
                    UpdatedAt = DateTime.UtcNow
                });

                await _db.SaveChangesAsync();
                return Ok(new { message = "Location updated." });
            }

            private async Task<List<object>> GetRouteIntersectionStatuses(int routeId)
            {
                var routeIntersections = await _db.RouteIntersections
                    .Where(ri => ri.RouteId == routeId)
                    .Include(ri => ri.Intersection)
                        .ThenInclude(i => i!.TrafficLights)
                    .Include(ri => ri.Intersection)
                        .ThenInclude(i => i!.PoliceOverrides)
                    .OrderBy(ri => ri.SequenceOrder)
                    .ToListAsync();

                var result = new List<object>();

                foreach (var ri in routeIntersections)
                {
                    var intersection = ri.Intersection!;
                    var policeActive = intersection.PoliceOverrides
                        .Any(o => o.IsActive && o.EndTime == null);

                    if (policeActive)
                    {
                        result.Add(new
                        {
                            SequenceOrder = ri.SequenceOrder,
                            IntersectionId = intersection.IntersectionId,
                            IntersectionName = intersection.Name,
                            District = intersection.District,
                            Latitude = intersection.Latitude,
                            Longitude = intersection.Longitude,
                            CurrentColor = "PoliceYellow",
                            SecondsRemaining = 0,
                            IsPoliceControlled = true,
                            Warning = "⚠ Police directing traffic here"
                        });
                    }
                    else
                    {
                        var light = intersection.TrafficLights.FirstOrDefault();
                        string color = "Offline";
                        int seconds = 0;

                        if (light != null)
                        {
                            int cycle = light.GreenSeconds + light.YellowSeconds + light.RedSeconds;
                            int pos = (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() % cycle);
                            (color, seconds) = pos < light.GreenSeconds
                                ? ("Green", light.GreenSeconds - pos)
                                : pos < light.GreenSeconds + light.YellowSeconds
                                    ? ("Yellow", light.YellowSeconds - (pos - light.GreenSeconds))
                                    : ("Red", light.RedSeconds - (pos - light.GreenSeconds - light.YellowSeconds));
                        }

                        result.Add(new
                        {
                            SequenceOrder = ri.SequenceOrder,
                            IntersectionId = intersection.IntersectionId,
                            IntersectionName = intersection.Name,
                            District = intersection.District,
                            Latitude = intersection.Latitude,
                            Longitude = intersection.Longitude,
                            CurrentColor = color,
                            SecondsRemaining = seconds,
                            IsPoliceControlled = false,
                            Warning = (string?)null
                        });
                    }
                }

                return result;
            }
        }
    }
}
