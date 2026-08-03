using System;

namespace wipmanagement.api.Models
{
    public class Report
    {
        public int ReportId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string JsonPayload { get; set; } = string.Empty; // store generated report data as JSON
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int? GeneratedByEmployeeId { get; set; }
        public bool IsDeleted { get; set; } = false;

        public Employee? GeneratedBy { get; set; }
    }
}
