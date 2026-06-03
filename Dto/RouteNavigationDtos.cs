namespace Traffic_lights.Dto;

public class CheckRoutePathDto
{
    public decimal StartLatitude { get; set; }
    public decimal StartLongitude { get; set; }
    public decimal DestLatitude { get; set; }
    public decimal DestLongitude { get; set; }
}

public class IntersectionPathResponseDto
{
    public int IntersectionId { get; set; }
    public string Name { get; set; } = "";
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string CurrentStatus { get; set; } = "";
    public List<LightDetailsDto> TrafficLights { get; set; } = new();
}

public class LightDetailsDto
{
    public int LightId { get; set; }
    public string Direction { get; set; } = "";
    public string CurrentColor { get; set; } = "";
    public int SecondsRemaining { get; set; }
}
