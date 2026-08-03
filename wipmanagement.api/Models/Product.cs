using System.ComponentModel.DataAnnotations;

namespace wipmanagement.api.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        [MaxLength(50)]
        public string ProductCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Status { get; set; } = "Active";

        public string QRCode { get; set; } = string.Empty;

        // Category of the product (e.g., Electronics, Hardware)
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        // Quantity available
        public int Quantity { get; set; }
        public bool IsDeleted { get; set; }

        public ICollection<WipInventory> WipInventories { get; set; } = new List<WipInventory>();
    }
}