using System;

namespace Traffic_lights.Models;

public class TrafficEvent
{
    public int EventId { get; set; }
    public int IntersectionId { get; set; }
    public string EventType { get; set; } = "";
    public string Severity { get; set; } = "medium";
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public DateTime? EndTime { get; set; }
    public string? Description { get; set; }

    public virtual Intersection Intersection { get; set; } = null!;
}
