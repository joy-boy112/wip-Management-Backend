using System.ComponentModel.DataAnnotations;

namespace wipmanagement.api.Models
{
    public class Warehouse
    {
        [Key]
        public int WarehouseId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        // Soft delete flag
        public bool IsDeleted { get; set; }

        public ICollection<Rack> Racks { get; set; } = new List<Rack>();
    }
}