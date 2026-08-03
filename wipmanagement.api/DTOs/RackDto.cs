namespace wipmanagement.api.DTOs
{
    public class RackDto
    {
        public int RackId { get; set; }
        public string RackCode { get; set; } = string.Empty;
        public int WarehouseId { get; set; }
        public int Capacity { get; set; }
        public int Occupied { get; set; } 
        public int Available { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}