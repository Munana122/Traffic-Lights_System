using System;

namespace Traffic_lights.Models;

public class PoliceOverride
{
    public int OverrideId { get; set; }
    public int IntersectionId { get; set; }
    public int OfficerId { get; set; }
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public DateTime? EndTime { get; set; }
    public string? Reason { get; set; }
    public bool IsActive { get; set; } = true;

    public virtual Intersection Intersection { get; set; } = null!;
    public virtual PoliceOfficer Officer { get; set; } = null!;
}
