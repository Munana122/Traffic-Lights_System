using Microsoft.EntityFrameworkCore;
using Traffic_lights.Data;
using Traffic_lights.Dto;
using Traffic_lights.Models;

namespace Traffic_lights.Services;

public class TrafficLightService
{
    private readonly AppDbContext _db;

    public TrafficLightService(AppDbContext db) => _db = db;

    public async Task<List<TrafficLightStatusDto>> GetAllStatusesAsync()
    {
        var intersections = await _db.Intersections
            .Include(i => i.TrafficLights)
            .Include(i => i.PoliceOverrides)
            .Where(i => i.Status == "active")
            .ToListAsync();

        return intersections.Select(BuildStatus).ToList();
    }

    public async Task<TrafficLightStatusDto?> GetStatusAsync(int intersectionId)
    {
        var intersection = await _db.Intersections
            .Include(i => i.TrafficLights)
            .Include(i => i.PoliceOverrides)
            .FirstOrDefaultAsync(i => i.IntersectionId == intersectionId);

        return intersection == null ? null : BuildStatus(intersection);
    }

    public async Task<List<LightDetailDto>?> GetLightsAtIntersectionAsync(int intersectionId)
    {
        var exists = await _db.Intersections.AnyAsync(i => i.IntersectionId == intersectionId);
        if (!exists) return null;

        var lights = await _db.TrafficLights
            .Where(l => l.IntersectionId == intersectionId)
            .ToListAsync();

        return lights.Select(l => new LightDetailDto
        {
            LightId = l.LightId,
            Direction = l.Direction,
            CurrentColor = l.CurrentColor,
            Mode = l.Mode,
            LastUpdated = l.LastUpdated
        }).ToList();
    }

    public async Task<List<TrafficLightStatusDto>> GetByDistrictAsync(string district)
    {
        var intersections = await _db.Intersections
            .Include(i => i.TrafficLights)
            .Include(i => i.PoliceOverrides)
            .Where(i => i.District == district && i.Status == "active")
            .ToListAsync();

        return intersections.Select(BuildStatus).ToList();
    }

    private static TrafficLightStatusDto BuildStatus(Intersection intersection)
    {
        var policeActive = intersection.PoliceOverrides.Any(o => o.IsActive && o.EndTime == null);

        if (policeActive)
            return new TrafficLightStatusDto
            {
                IntersectionId = intersection.IntersectionId,
                IntersectionName = intersection.Name,
                District = intersection.District,
                CurrentColor = "PoliceYellow",
                SecondsRemaining = 0,
                IsPoliceControlled = true
            };

        var light = intersection.TrafficLights.FirstOrDefault();
        if (light == null)
            return new TrafficLightStatusDto
            {
                IntersectionId = intersection.IntersectionId,
                IntersectionName = intersection.Name,
                District = intersection.District,
                CurrentColor = "Offline",
                SecondsRemaining = 0
            };

        var (color, remaining) = ComputePhase(light);
        return new TrafficLightStatusDto
        {
            IntersectionId = intersection.IntersectionId,
            IntersectionName = intersection.Name,
            District = intersection.District,
            CurrentColor = color,
            SecondsRemaining = remaining,
            IsPoliceControlled = false
        };
    }

    private static (string color, int secondsRemaining) ComputePhase(TrafficLight light)
    {
        int cycleSecs = light.GreenSeconds + light.YellowSeconds + light.RedSeconds;
        long unixSec = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        int posInCycle = (int)(unixSec % cycleSecs);

        if (posInCycle < light.GreenSeconds)
            return ("Green", light.GreenSeconds - posInCycle);

        if (posInCycle < light.GreenSeconds + light.YellowSeconds)
            return ("Yellow", light.YellowSeconds - (posInCycle - light.GreenSeconds));

        return ("Red", light.RedSeconds - (posInCycle - light.GreenSeconds - light.YellowSeconds));
    }
}
