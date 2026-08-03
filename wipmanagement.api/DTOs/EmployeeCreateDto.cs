namespace wipmanagement.api.DTOs
{
    public class EmployeeCreateDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Shift { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}