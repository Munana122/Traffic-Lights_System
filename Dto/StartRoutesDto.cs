namespace Traffic_lights.Dto
{
    public class StartRoutesDto
    {
        public int DriverId { get; set; }
        public string StartLocation { get; set; } = "";
        public string Destination { get; set; } = "";
        public decimal StartLatitude { get; set; }
        public decimal StartLongitude { get; set; }
        public decimal DestLatitude { get; set; }
        public decimal DestLongitude { get; set; }
        public List<int>? IntersectionIds { get; set; }
    }
}
