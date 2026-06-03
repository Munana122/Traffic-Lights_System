using System.ComponentModel.DataAnnotations;

namespace Traffic_lights.Dto
{
    public class CreateDriverDto
    {
        [Required(ErrorMessage = "Driver full name is required.")]
        [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "License number is required.")]
        [StringLength(50, ErrorMessage = "License number cannot exceed 50 characters.")]
        public string LicenseNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vehicle plate number is required.")]
        [StringLength(20, ErrorMessage = "Vehicle plate cannot exceed 20 characters.")]
        public string VehiclePlate { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(20, ErrorMessage = "Phone number is too long.")]
        public string? Phone { get; set; }
    }
    public class UpdateDriverDto : CreateDriverDto
    {
    }
}
