using Microsoft.AspNetCore.SignalR;

namespace Traffic_lights.Hubs;

public class TrafficHub : Hub
{
    public async Task JoinIntersectionGroup(string intersectionId)
        => await Groups.AddToGroupAsync(Context.ConnectionId, $"intersection-{intersectionId}");

    public async Task LeaveIntersectionGroup(string intersectionId)
        => await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"intersection-{intersectionId}");

    public async Task JoinDriverGroup(string driverId)
        => await Groups.AddToGroupAsync(Context.ConnectionId, $"driver-{driverId}");

    public async Task LeaveDriverGroup(string driverId)
        => await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"driver-{driverId}");
}
