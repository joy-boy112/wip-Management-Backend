using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace wipmanagement.api.Models
{
    public class Employee
    {
        [Key]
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

        public string Department { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string Shift { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Access Permissions stored as comma-separated string (e.g., "Dashboard,Inventory,Reports")
        public string Access { get; set; } = string.Empty;  // Comma-separated access permissions

        // Navigation
        public ICollection<AuditHistory> AuditHistories { get; set; } = new List<AuditHistory>();

    }
}
