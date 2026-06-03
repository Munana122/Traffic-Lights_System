namespace Traffic_lights.Dto
{
    public class LocationUpdate
    {
        public int DriverId { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public float Speed { get; set; }
    }
}
