using System;
using wipmanagement.api.Models;

namespace wipmanagement.api.DTOs
{
    public class CreateCheckoutRequestDto
    {
        public int InventoryId { get; set; }
        public int EmployeeId { get; set; }
        public int Quantity { get; set; }
        public string Reason { get; set; }
    }

    public class CheckoutRequestDto
    {
        public int CheckoutRequestId { get; set; }
        public int InventoryId { get; set; }
        public int EmployeeId { get; set; }
        public int Quantity { get; set; }
        public CheckoutRequestStatus Status { get; set; }
        public DateTime RequestedDate { get; set; }
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string Reason { get; set; }
    }

    public class ApproveRejectDto
    {
        public int RequestId { get; set; }
        public int ApprovedBy { get; set; }
        public string Reason { get; set; }
    }
}
