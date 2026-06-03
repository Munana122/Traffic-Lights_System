using Microsoft.AspNetCore.SignalR;
using Traffic_lights.Hubs;

namespace Traffic_lights.Services;

public class LightTickerService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHubContext<TrafficHub> _hub;

    public LightTickerService(IServiceScopeFactory scopeFactory, IHubContext<TrafficHub> hub)
    { _scopeFactory = scopeFactory; _hub = hub; }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);

            using var scope = _scopeFactory.CreateScope();
            var svc = scope.ServiceProvider.GetRequiredService<TrafficLightService>();
            var statuses = await svc.GetAllStatusesAsync();

            foreach (var s in statuses)
                await _hub.Clients.Group($"intersection-{s.IntersectionId}")
                    .SendAsync("LightStateChanged", s, stoppingToken);
        }
    }
}
