using System.ComponentModel.DataAnnotations;

namespace wipmanagement.api.Models
{
    public class WipInventory
    {
        [Key]
        public int WipInventoryId { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int RackId { get; set; }
        public Rack Rack { get; set; } = null!;

        public int Quantity { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
        // New fields to track employee-created inventory
        public int? CreatedByEmployeeId { get; set; }
        public DateTime? CreatedDate { get; set; }

        // Soft delete flag
        public bool IsDeleted { get; set; }

        public ICollection<CheckIn> CheckIns { get; set; } = new List<CheckIn>();
        public ICollection<CheckOut> CheckOuts { get; set; } = new List<CheckOut>();
    }
}