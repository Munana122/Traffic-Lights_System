using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Traffic_lights.Data;
using Traffic_lights.Hubs;
using Traffic_lights.Models;
using Traffic_lights.Services;

namespace Traffic_lights.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PoliceOverrideController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IHubContext<TrafficHub> _hub;
        private readonly NotificationService _notificationSvc;

        public PoliceOverrideController(
            AppDbContext db,
            IHubContext<TrafficHub> hub,
            NotificationService notificationSvc)
        {
            _db = db;
            _hub = hub;
            _notificationSvc = notificationSvc;
        }

        [HttpPost("activate")]
        public async Task<IActionResult> Activate([FromBody] ActivateRequest req)
        {
            var intersection = await _db.Intersections.FindAsync(req.IntersectionId);
            if (intersection == null) return NotFound("Intersection not found.");

            var officer = await _db.PoliceOfficers.FindAsync(req.OfficerId);
            if (officer == null) return NotFound("Officer not found.");
            var existing = await _db.PoliceOverrides
                .Where(o => o.IntersectionId == req.IntersectionId && o.IsActive)
                .ToListAsync();
            existing.ForEach(o => { o.IsActive = false; o.EndTime = DateTime.UtcNow; });
            _db.PoliceOverrides.Add(new PoliceOverride
            {
                IntersectionId = req.IntersectionId,
                OfficerId = req.OfficerId,
                Reason = req.Reason,
                StartTime = DateTime.UtcNow,
                IsActive = true
            });

            var lights = await _db.TrafficLights
                .Where(l => l.IntersectionId == req.IntersectionId)
                .ToListAsync();
            lights.ForEach(l =>
            {
                l.Mode = "police_override";
                l.CurrentColor = "police_yellow";
                l.LastUpdated = DateTime.UtcNow;
            });

            await _db.SaveChangesAsync();

            await _hub.Clients.Group($"intersection-{req.IntersectionId}")
                .SendAsync("LightStateChanged", new
                {
                    IntersectionId = req.IntersectionId,
                    IntersectionName = intersection.Name,
                    Color = "PoliceYellow",
                    SecondsRemaining = 0,
                    IsPoliceControlled = true,
                    OfficerName = officer.FullName,
                    Reason = req.Reason
                });
            await _notificationSvc.NotifyAffectedDriversAsync(
                req.IntersectionId,
                $"⚠ Police directing traffic at {intersection.Name}. Follow officer instructions."
            );

            return Ok(new { message = $"Police override activated at {intersection.Name}" });
        }

        [HttpPost("deactivate")]
        public async Task<IActionResult> Deactivate([FromBody] DeactivateRequest req)
        {
            var intersection = await _db.Intersections.FindAsync(req.IntersectionId);
            if (intersection == null) return NotFound("Intersection not found.");

            var overrides = await _db.PoliceOverrides
                .Where(o => o.IntersectionId == req.IntersectionId && o.IsActive)
                .ToListAsync();

            if (!overrides.Any())
                return BadRequest("No active police override at this intersection.");

            overrides.ForEach(o => { o.IsActive = false; o.EndTime = DateTime.UtcNow; });

            var lights = await _db.TrafficLights
                .Where(l => l.IntersectionId == req.IntersectionId)
                .ToListAsync();
            lights.ForEach(l =>
            {
                l.Mode = "automatic";
                l.CurrentColor = "red";    
                l.LastUpdated = DateTime.UtcNow;
            });

            await _db.SaveChangesAsync();

            await _hub.Clients.Group($"intersection-{req.IntersectionId}")
                .SendAsync("LightStateChanged", new
                {
                    IntersectionId = req.IntersectionId,
                    IntersectionName = intersection.Name,
                    Color = "Red",
                    IsPoliceControlled = false,
                    Message = "Traffic lights resuming automatic operation."
                });

            await _notificationSvc.NotifyAffectedDriversAsync(
                req.IntersectionId,
                $"✅ {intersection.Name} has resumed normal automatic traffic light operation."
            );

            return Ok(new { message = $"Police override deactivated at {intersection.Name}" });
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveOverrides()
        {
            var active = await _db.PoliceOverrides
                .Where(o => o.IsActive)
                .Include(o => o.Intersection)
                .Include(o => o.Officer)
                .Select(o => new
                {
                    o.OverrideId,
                    IntersectionName = o.Intersection!.Name,
                    OfficerName = o.Officer!.FullName,
                    OfficerBadge = o.Officer.BadgeNumber,
                    o.Reason,
                    o.StartTime,
                    DurationMinutes = (int)(DateTime.UtcNow - o.StartTime).TotalMinutes
                })
                .ToListAsync();

            return Ok(active);
        }
    }

    public record ActivateRequest(int IntersectionId, int OfficerId, string? Reason);
    public record DeactivateRequest(int IntersectionId);
}