using System.Collections.Generic;

namespace Traffic_lights.Models;

public class Intersection
{
    public int IntersectionId { get; set; }
    public string Name { get; set; } = "";
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? District { get; set; }
    public string Status { get; set; } = "active";

    public virtual ICollection<TrafficLight> TrafficLights { get; set; } = new List<TrafficLight>();
    public virtual ICollection<PoliceOverride> PoliceOverrides { get; set; } = new List<PoliceOverride>();
    public virtual ICollection<TrafficEvent> TrafficEvents { get; set; } = new List<TrafficEvent>();
    public virtual ICollection<RouteIntersection> RouteIntersections { get; set; } = new List<RouteIntersection>();
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
