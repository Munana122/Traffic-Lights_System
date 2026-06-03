using Microsoft.EntityFrameworkCore;
using Traffic_lights.Models;
using Route = Traffic_lights.Models.Route;

namespace Traffic_lights.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Intersection> Intersections { get; set; }
    public DbSet<TrafficLight> TrafficLights { get; set; }
    public DbSet<PoliceOfficer> PoliceOfficers { get; set; }
    public DbSet<PoliceOverride> PoliceOverrides { get; set; }
    public DbSet<TrafficEvent> TrafficEvents { get; set; }
    public DbSet<Driver> Drivers { get; set; }
    public DbSet<Route> Routes { get; set; }
    public DbSet<RouteIntersection> RouteIntersections { get; set; }
    public DbSet<LiveDriverLocation> LiveDriverLocations { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TrafficLight>().HasKey(t => t.LightId);
        modelBuilder.Entity<PoliceOverride>().HasKey(p => p.OverrideId);
        modelBuilder.Entity<TrafficEvent>().HasKey(e => e.EventId);
        modelBuilder.Entity<Driver>().HasKey(d => d.DriverId);
        modelBuilder.Entity<Route>().HasKey(r => r.RouteId);
        modelBuilder.Entity<RouteIntersection>().HasKey(ri => ri.RouteIntersectionId);
        modelBuilder.Entity<LiveDriverLocation>().HasKey(l => l.LocationId);
        modelBuilder.Entity<Notification>().HasKey(n => n.NotificationId);
        modelBuilder.Entity<PoliceOfficer>().HasKey(o => o.OfficerId);

        modelBuilder.Entity<TrafficLight>()
            .HasOne(t => t.Intersection)
            .WithMany(i => i.TrafficLights)
            .HasForeignKey(t => t.IntersectionId);

        modelBuilder.Entity<PoliceOverride>()
            .HasOne(p => p.Intersection)
            .WithMany(i => i.PoliceOverrides)
            .HasForeignKey(p => p.IntersectionId);

        modelBuilder.Entity<PoliceOverride>()
            .HasOne(p => p.Officer)
            .WithMany(o => o.Overrides)
            .HasForeignKey(p => p.OfficerId);

        modelBuilder.Entity<TrafficEvent>()
            .HasOne(e => e.Intersection)
            .WithMany(i => i.TrafficEvents)
            .HasForeignKey(e => e.IntersectionId);

        modelBuilder.Entity<Route>()
            .HasOne(r => r.Driver)
            .WithMany(d => d.Routes)
            .HasForeignKey(r => r.DriverId);

        modelBuilder.Entity<RouteIntersection>()
            .HasOne(ri => ri.Route)
            .WithMany(r => r.RouteIntersections)
            .HasForeignKey(ri => ri.RouteId);

        modelBuilder.Entity<RouteIntersection>()
            .HasOne(ri => ri.Intersection)
            .WithMany(i => i.RouteIntersections)
            .HasForeignKey(ri => ri.IntersectionId);

        modelBuilder.Entity<LiveDriverLocation>()
            .HasOne(l => l.Driver)
            .WithMany(d => d.LocationHistory)
            .HasForeignKey(l => l.DriverId);

        modelBuilder.Entity<Notification>()
            .HasOne(n => n.Driver)
            .WithMany(d => d.Notifications)
            .HasForeignKey(n => n.DriverId);

        modelBuilder.Entity<Notification>()
            .HasOne(n => n.Intersection)
            .WithMany(i => i.Notifications)
            .HasForeignKey(n => n.IntersectionId);
    }
}
