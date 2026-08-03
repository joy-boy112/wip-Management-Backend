using System.ComponentModel.DataAnnotations;

namespace wipmanagement.api.DTOs
{
    public class RackUpdateDto
    {
        public int RackId { get; set; }

        [Required]
        [MaxLength(50)]
        public string RackCode { get; set; } = string.Empty;

        [Required]
        public int WarehouseId { get; set; }

        [Range(0, int.MaxValue)]
        public int Capacity { get; set; }
    }
}