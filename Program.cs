using Microsoft.EntityFrameworkCore;
using Traffic_lights.Data;
using Traffic_lights.Hubs;
using Traffic_lights.Services;

namespace Traffic_lights;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

        builder.Services.AddScoped<TrafficLightService>();
        builder.Services.AddScoped<NotificationService>();
        builder.Services.AddScoped<RouteNavigationService>();
        builder.Services.AddSignalR();
        builder.Services.AddHostedService<LightTickerService>();
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddScoped<DriverService>();
        builder.Services.AddSwaggerGen();
        builder.Services.AddCors(opt =>
            opt.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

        var app = builder.Build();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseCors();
        app.MapControllers();
        app.MapHub<TrafficHub>("/hubs/traffic");
        app.Run();
    }
}
