using System;

namespace wipmanagement.api.Models
{
    public enum CheckoutRequestStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }

    public class CheckoutRequest
    {
        public int CheckoutRequestId { get; set; }
        public int InventoryId { get; set; }
        public int EmployeeId { get; set; }
        public int Quantity { get; set; }
        public CheckoutRequestStatus Status { get; set; } = CheckoutRequestStatus.Pending;
        public DateTime RequestedDate { get; set; } = DateTime.UtcNow;
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string Reason { get; set; }

        // Navigation
        public WipInventory Inventory { get; set; }
    }
}
