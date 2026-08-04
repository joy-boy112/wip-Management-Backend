namespace wipmanagement.api.DTOs
{
    public class EmployeeResponse
    {
        // Employee unique identifier
        public int EmployeeId { get; set; }

        // Employee code (e.g., EMP001)
        public string EmployeeCode { get; set; } = string.Empty;

        // Employee full name
        public string Name { get; set; } = string.Empty;

        // Employee email address
        public string Email { get; set; } = string.Empty;

        // Department assignment
        public string Department { get; set; } = string.Empty;

        // Role/Position (e.g., Admin, Supervisor, Operator)
        public string Role { get; set; } = string.Empty;

        // Shift assignment
        public string Shift { get; set; } = string.Empty;

        // Employee active status
        public bool IsActive { get; set; }

        // Employee creation date (UTC)
        public DateTime CreatedAt { get; set; }

        // Access permissions as comma-separated string (e.g., "Dashboard,Inventory,Reports")
        public string Access { get; set; } = string.Empty;
    }
}
