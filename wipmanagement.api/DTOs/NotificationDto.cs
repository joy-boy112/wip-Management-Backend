namespace wipmanagement.api.DTOs
{
    public class NotificationCreateDto
    {
        public int? EmployeeId { get; set; }
        public int? ActorEmployeeId { get; set; }
        public int? RecipientEmployeeId { get; set; }
        public string? RecipientRole { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int? CheckOutId { get; set; }
    }

    public class NotificationUpdateDto
    {
        public bool IsRead { get; set; }
    }

    public class NotificationResponseDto
    {
        public int NotificationId { get; set; }
        public string? NotificationType { get; set; }
        public int? CheckOutId { get; set; }
        public int? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int? ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public int? Quantity { get; set; }
        public string? WarehouseName { get; set; }
        public string? RackCode { get; set; }
        public string? Status { get; set; }
        public string? RecipientRole { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public System.DateTime Timestamp { get; set; }
    }
}
