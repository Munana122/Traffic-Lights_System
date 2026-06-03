namespace Traffic_lights.Dto;

public class TrafficLightStatusDto
{
    public int IntersectionId { get; set; }
    public string IntersectionName { get; set; } = "";
    public string? District { get; set; }
    public string CurrentColor { get; set; } = "";
    public int SecondsRemaining { get; set; }
    public bool IsPoliceControlled { get; set; }
}

public class LightDetailDto
{
    public int LightId { get; set; }
    public string? Direction { get; set; }
    public string CurrentColor { get; set; } = "";
    public string Mode { get; set; } = "";
    public DateTime LastUpdated { get; set; }
}


