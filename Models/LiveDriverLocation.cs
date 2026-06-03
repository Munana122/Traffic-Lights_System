using System;

namespace Traffic_lights.Models;

public class LiveDriverLocation
{
    public int LocationId { get; set; }
    public int DriverId { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public float Speed { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public virtual Driver Driver { get; set; } = null!;
}
