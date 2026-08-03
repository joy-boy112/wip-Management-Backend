namespace wipmanagement.api.DTOs
{
    public class WipInventoryDto
    {
        public int WipInventoryId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public string ProductStatus { get; set; } = string.Empty;

        public int RackId { get; set; }
        public string RackCode { get; set; } = string.Empty;
        public string WarehouseName { get; set; } = string.Empty;
        public int RackCapacity { get; set; }
        public int RackOccupied { get; set; }

        // Additional fields required by frontend
        public int Capacity { get; set; }
        public int Occupied { get; set; }
        public int Available { get; set; }
        public string Status { get; set; } = string.Empty;

        public int Quantity { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}