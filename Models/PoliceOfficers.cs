namespace Traffic_lights.Models
{
    public class PoliceOfficers
    {
        public int OfficerId { get; set; }
        public string FullName { get; set; } = "";
        public string BadgeNumber { get; set; } = "";
        public string? Station { get; set; }
        public string? Phone { get; set; }

        public ICollection<PoliceOverride> Overrides { get; set; } = new List<PoliceOverride>();
    }
}
