using System.ComponentModel.DataAnnotations;

namespace wipmanagement.api.Models
{
    public class CheckIn
    {
        [Key]
        public int CheckInId { get; set; }

        public int WipInventoryId { get; set; }
        public WipInventory WipInventory { get; set; } = null!;

        public int Quantity { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;
    }
}