using System.ComponentModel.DataAnnotations;

namespace wipmanagement.api.Models
{
    public class CheckOut
    {
        [Key]
        public int CheckOutId { get; set; }

        public int WipInventoryId { get; set; }
        public WipInventory WipInventory { get; set; } = null!;

        public int Quantity { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        // Request status: Pending, Approved, Rejected
        public string Status { get; set; } = "Pending";
    }
}