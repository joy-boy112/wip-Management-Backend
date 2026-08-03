using System.ComponentModel.DataAnnotations;

namespace wipmanagement.api.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }
        public int? EmployeeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        // Notification status mirrors checkout status when applicable (Pending/Approved/Rejected)
        public string Status { get; set; } = string.Empty;
        public string RecipientRole { get; set; } = string.Empty;
        public int? RecipientEmployeeId { get; set; }
        public int? CheckOutId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        public Employee? Employee { get; set; }
    }
}
