using System.ComponentModel.DataAnnotations;

namespace wipmanagement.api.Models
{
    public class Shift
    {
        [Key]
        public int ShiftId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public TimeOnly Start { get; set; }
        public TimeOnly End { get; set; }

        public bool IsActive { get; set; }
    }
}