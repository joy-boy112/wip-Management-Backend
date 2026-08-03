using System.ComponentModel.DataAnnotations;

namespace wipmanagement.api.Models
{
    public class Rack
    {
        [Key]
        public int RackId { get; set; }

        [Required]
        [MaxLength(50)]
        public string RackCode { get; set; } = string.Empty;

        public int WarehouseId { get; set; }
        public Warehouse Warehouse { get; set; } = null!;

        public int Capacity { get; set; }
        public int Occupied { get; set; }

        // Soft delete flag
        public bool IsDeleted { get; set; }

        public ICollection<WipInventory> WipInventories { get; set; } = new List<WipInventory>();
    }
}