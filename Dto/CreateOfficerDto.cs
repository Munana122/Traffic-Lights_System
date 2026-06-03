using System.ComponentModel.DataAnnotations;

namespace Traffic_lights.Dto
{
    public class CreateOfficerDto
    {
        [Required(ErrorMessage = "Officer full name is required.")]
        [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Badge number is required for identification.")]
        [StringLength(50, ErrorMessage = "Badge number cannot exceed 50 characters.")]
        public string BadgeNumber { get; set; } = string.Empty;

        [StringLength(150, ErrorMessage = "Station name cannot exceed 150 characters.")]
        public string? Station { get; set; }

        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(20, ErrorMessage = "Phone number is too long.")]
        public string? Phone { get; set; }
    }
}