namespace Traffic_lights.Dto
{
    public class UpdateOfficerDto
    {
        public string FullName { get; set; } = "";
        public string BadgeNumber { get; set; } = "";
        public string? Station { get; set; }
        public string? Phone { get; set; }
    }
}
