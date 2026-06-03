namespace Traffic_lights.Models
{
    public class Drivers
    {
        public int DriverId { get; set; }
        public string FullName { get; set; } = "";
        public string? LicenseNumber { get; set; }
        public string? VehiclePlate { get; set; }
        public string? Phone { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties (relationships)
        public ICollection<Route> Routes { get; set; } = new List<Route>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<LiveDriverLocation> LocationHistory { get; set; } = new List<LiveDriverLocation>();
    }
}
