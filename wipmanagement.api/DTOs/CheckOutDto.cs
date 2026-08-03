namespace wipmanagement.api.DTOs
{
    public class CheckOutDto
    {
        // Fields used for creating a checkout request
        public int WipInventoryId { get; set; }
        public int Quantity { get; set; }
        public int EmployeeId { get; set; }

        // Optional/read-only fields used when returning request information
        public int CheckOutId { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
