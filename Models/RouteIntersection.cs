using System;

namespace Traffic_lights.Models;

public class RouteIntersection
{
    public int RouteIntersectionId { get; set; }
    public int RouteId { get; set; }
    public int IntersectionId { get; set; }
    public int SequenceOrder { get; set; }
    public DateTime? EstimatedArrivalTime { get; set; }

    public virtual Route Route { get; set; } = null!;
    public virtual Intersection Intersection { get; set; } = null!;
}
