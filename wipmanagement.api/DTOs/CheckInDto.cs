using System.ComponentModel.DataAnnotations;

namespace wipmanagement.api.DTOs
{
    public class CheckInDto
    {
        // Validation is performed in the service layer. Keep DTO simple to avoid
        // duplicate/incorrect model-binding validation messages on the API surface.
        public int ProductId { get; set; }

        public int RackId { get; set; }

        public int Quantity { get; set; }

        public int EmployeeId { get; set; }
    }
}
