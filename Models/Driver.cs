using System;
using System.Collections.Generic;

namespace Traffic_lights.Models;

public class Driver
{
    public int DriverId { get; set; }
    public string FullName { get; set; } = "";
    public string? LicenseNumber { get; set; }
    public string? VehiclePlate { get; set; }
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual ICollection<Route> Routes { get; set; } = new List<Route>();
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public virtual ICollection<LiveDriverLocation> LocationHistory { get; set; } = new List<LiveDriverLocation>();
}
