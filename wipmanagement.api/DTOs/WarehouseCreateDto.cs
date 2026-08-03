using System.ComponentModel.DataAnnotations;

namespace wipmanagement.api.DTOs
{
    public class WarehouseCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Location { get; set; } = string.Empty;
    }
}