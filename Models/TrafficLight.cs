using System;
using System.Collections.Generic;

namespace Traffic_lights.Models;

public class TrafficLight
{
    public int LightId { get; set; }
    public int IntersectionId { get; set; }
    public string? Direction { get; set; }
    public int GreenSeconds { get; set; }
    public int YellowSeconds { get; set; }
    public int RedSeconds { get; set; }
    public string CurrentColor { get; set; } = "red";
    public string Mode { get; set; } = "automatic";
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    public virtual Intersection Intersection { get; set; } = null!;
}
