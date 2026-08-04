namespace wipmanagement.api.DTOs
{
    public class EmployeeAccessDto
    {
        public bool Dashboard { get; set; }
        public bool Products { get; set; }
        public bool Employees { get; set; }
        public bool Wip { get; set; }
        public bool Inventory { get; set; }
        public bool CheckIn { get; set; }
        public bool CheckOut { get; set; }
        public bool Reports { get; set; }
        public bool Racks { get; set; }
        public bool Notifications { get; set; }
        public bool Prediction { get; set; }
    }
}
