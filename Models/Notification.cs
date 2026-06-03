using System;

namespace Traffic_lights.Models;

public class Notification
{
    public int NotificationId { get; set; }
    public int DriverId { get; set; }
    public int IntersectionId { get; set; }
    public string Message { get; set; } = "";
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } = false;

    public virtual Driver Driver { get; set; } = null!;
    public virtual Intersection Intersection { get; set; } = null!;
}
