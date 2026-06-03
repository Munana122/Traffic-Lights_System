using System.Collections.Generic;

namespace Traffic_lights.Models;

public class PoliceOfficer
{
    public int OfficerId { get; set; }
    public string FullName { get; set; } = "";
    public string BadgeNumber { get; set; } = "";
    public string? Station { get; set; }
    public string? Phone { get; set; }

    public virtual ICollection<PoliceOverride> Overrides { get; set; } = new List<PoliceOverride>();
}
