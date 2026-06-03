using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Traffic_lights.Data;
using Traffic_lights.Hubs;
using Traffic_lights.Models;

namespace Traffic_lights.Services;

public class NotificationService
{
    private readonly AppDbContext _db;
    private readonly IHubContext<TrafficHub> _hub;

    public NotificationService(AppDbContext db, IHubContext<TrafficHub> hub)
    { _db = db; _hub = hub; }

    public async Task NotifyAffectedDriversAsync(int intersectionId, string message)
    {
        var affectedDriverIds = await _db.RouteIntersections
            .Where(ri => ri.IntersectionId == intersectionId && ri.Route!.Status == "active")
            .Select(ri => ri.Route!.DriverId)
            .Distinct()
            .ToListAsync();

        foreach (var driverId in affectedDriverIds)
        {
            _db.Notifications.Add(new Notification
            {
                DriverId = driverId,
                IntersectionId = intersectionId,
                Message = message,
                SentAt = DateTime.UtcNow,
                IsRead = false
            });

            await _hub.Clients.Group($"driver-{driverId}")
                .SendAsync("TrafficAlert", new { intersectionId, message });
        }

        await _db.SaveChangesAsync();
    }
}
