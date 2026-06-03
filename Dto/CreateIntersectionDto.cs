namespace Traffic_lights.Dto;

public class CreateIntersectionDto
{
    public string Name { get; set; } = "";
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? District { get; set; }
    public string Status { get; set; } = "active";
}

public class UpdateIntersectionDto
{
    public string Name { get; set; } = "";
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? District { get; set; }
    public string Status { get; set; } = "active";
}
