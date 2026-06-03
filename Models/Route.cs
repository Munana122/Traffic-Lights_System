using System;
using System.Collections.Generic;

namespace Traffic_lights.Models;

public class Route
{
    public int RouteId { get; set; }
    public int DriverId { get; set; }
    public string? StartLocation { get; set; }
    public string? Destination { get; set; }
    public decimal StartLatitude { get; set; }
    public decimal StartLongitude { get; set; }
    public decimal DestLatitude { get; set; }
    public decimal DestLongitude { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "active";

    public virtual Driver Driver { get; set; } = null!;
    public virtual ICollection<RouteIntersection> RouteIntersections { get; set; } = new List<RouteIntersection>();
}
