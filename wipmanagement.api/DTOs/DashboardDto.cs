namespace wipmanagement.api.DTOs
{
    public class DashboardDto
    {
        public int TotalWip { get; set; }
        public int CheckInsToday { get; set; }
        public int CheckOutsToday { get; set; }
        public int CurrentInventory { get; set; }
        public string RunningShift { get; set; } = string.Empty;
        public int AvailableSpace { get; set; }
        public int OccupiedSpace { get; set; }
        public int Production { get; set; }
        public int Employees { get; set; }
        public List<ProductDto> LowStock { get; set; } = new List<ProductDto>();
    }
}