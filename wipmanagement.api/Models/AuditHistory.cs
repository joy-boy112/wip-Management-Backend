using System.ComponentModel.DataAnnotations;

namespace wipmanagement.api.Models
{
    public class AuditHistory
    {
        [Key]
        public int AuditHistoryId { get; set; }

        public string Action { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public string Details { get; set; } = string.Empty;
    }
}