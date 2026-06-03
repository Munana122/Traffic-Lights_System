using System.ComponentModel.DataAnnotations;

namespace Traffic_lights.DTOs
{
    public class CheckRoutePathDto
    {
        [Required]
        public decimal StartLatitude { get; set; }
        [Required]
        public decimal StartLongitude { get; set; }
        [Required]
        public decimal DestLatitude { get; set; }
        [Required]
        public decimal DestLongitude { get; set; }
    }

    public class IntersectionPathResponseDto
    {
        public int IntersectionId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string CurrentStatus { get; set; } = "active";
        public List<LightDetailsDto> TrafficLights { get; set; } = new();
    }

    public class LightDetailsDto
    {
        public int LightId { get; set; }
        public string Direction { get; set; } = string.Empty;
        public string CurrentColor { get; set; } = "Red";
        public int SecondsRemaining { get; set; }
    }
}