using System.ComponentModel.DataAnnotations;

namespace wipmanagement.api.DTOs
{
    public class EmployeeUpdateDto
    {
        public int EmployeeId { get; set; }

        [Required]
        [MaxLength(20)]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Department { get; set; } = string.Empty; 

        [MaxLength(50)]
        public string Role { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Shift { get; set; } = string.Empty;

        // Optional: if provided, update password
        [MinLength(6)]
        public string? Password { get; set; }

        // Optional: Access permissions (comma-separated string)
        public string? Access { get; set; }
    }
}
