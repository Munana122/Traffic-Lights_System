using Microsoft.EntityFrameworkCore;
using Traffic_lights.Data;
using Traffic_lights.Dto;

namespace Traffic_lights.Services
{
    public class RouteNavigationService
    {
        private readonly AppDbContext _db;
        private readonly TrafficLightService _trafficLightService; // Reuse your existing cycle logic!

        public RouteNavigationService(AppDbContext db, TrafficLightService trafficLightService)
        {
            _db = db;
            _trafficLightService = trafficLightService;
        }

        public async Task<List<IntersectionPathResponseDto>> GetIntersectionsOnPathAsync(CheckRoutePathDto dto)
        {
            // 1. Calculate the bounding box area of the trip
            decimal minLat = Math.Min(dto.StartLatitude, dto.DestLatitude);
            decimal maxLat = Math.Max(dto.StartLatitude, dto.DestLatitude);
            decimal minLng = Math.Min(dto.StartLongitude, dto.DestLongitude);
            decimal maxLng = Math.Max(dto.StartLongitude, dto.DestLongitude);

            // Add a small buffer zone (approx 500 meters) around the path so we don't miss nearby junctions
            decimal buffer = 0.005m;
            minLat -= buffer; maxLat += buffer;
            minLng -= buffer; maxLng += buffer;

            // 2. Fetch intersections located inside this corridor
            var intersectionsInRange = await _db.Intersections
                .Include(i => i.TrafficLights)
                .Where(i => i.Latitude >= minLat && i.Latitude <= maxLat &&
                            i.Longitude >= minLng && i.Longitude <= maxLng &&
                            i.Status == "active")
                .ToListAsync();

            // 3. Get the active, live timing states for all traffic lights city-wide
            var liveTrafficStates = await _trafficLightService.GetAllStatusesAsync();

            // 4. Map the intersection data together with the live countdown states
            var response = intersectionsInRange.Select(i => new IntersectionPathResponseDto
            {
                IntersectionId = i.IntersectionId,
                Name = i.Name,
                Latitude = i.Latitude,
                Longitude = i.Longitude,
                CurrentStatus = i.Status,
                TrafficLights = i.TrafficLights.Select(tl => {
                    var liveState = liveTrafficStates.FirstOrDefault(s => s.IntersectionId == i.IntersectionId);
                    return new LightDetailsDto
                    {
                        LightId = tl.LightId,
                        Direction = tl.Direction ?? "Unknown",
                        CurrentColor = liveState?.CurrentColor ?? "Red",
                        SecondsRemaining = liveState?.SecondsRemaining ?? 0
                    };
                }).ToList()
            }).ToList();

            return response;
        }
    }
}