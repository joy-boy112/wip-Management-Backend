namespace wipmanagement.api.DTOs
{
    public class ReportCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string JsonPayload { get; set; } = string.Empty;
        public int? GeneratedByEmployeeId { get; set; }
    }

    public class ReportResponseDto
    {
        public int ReportId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string JsonPayload { get; set; } = string.Empty;
        public System.DateTime CreatedAt { get; set; }
        public int? GeneratedByEmployeeId { get; set; }
    }

    // Transaction-level report detail
    public class TransactionReportDetailDto
    {
        public int TransactionId { get; set; }
        public DateTime DateTime { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public string RackCode { get; set; } = string.Empty;
        public string TransactionType { get; set; } = string.Empty; // "CheckIn" or "CheckOut"
        public int Quantity { get; set; }
        public string Status { get; set; } = string.Empty; // For CheckOut: Pending, Approved, Rejected
    }

    // Filter parameters for reports
    public class ReportFilterDto
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int? ProductId { get; set; }
        public int? EmployeeId { get; set; }
        public int? WarehouseId { get; set; }
        public int? RackId { get; set; }
        public string? TransactionType { get; set; } // "CheckIn", "CheckOut", or null for both
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 100;
    }

    // Paginated response
    public class PaginatedTransactionReportDto
    {
        public List<TransactionReportDetailDto> Data { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (TotalCount + PageSize - 1) / PageSize;
    }

    // Dashboard statistics
    public class DashboardStatisticsDto
    {
        public int TotalProducts { get; set; }
        public int TotalCheckIns { get; set; }
        public int TotalCheckOuts { get; set; }
        public int ApprovedCheckOuts { get; set; }
        public int PendingCheckOuts { get; set; }
        public int RejectedCheckOuts { get; set; }
        public int CurrentInventoryQuantity { get; set; }
        public double WarehouseUtilizationPercentage { get; set; }
        public int WarehousesCount { get; set; }
        public int RacksCount { get; set; }
        public int EmployeesCount { get; set; }
        public List<LowStockProductDto> LowStockProducts { get; set; } = new();
    }

    // Low stock product detail
    public class LowStockProductDto
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int CurrentQuantity { get; set; }
        public int ThresholdQuantity { get; set; } = 10; // Low stock threshold
    }

    // Chart data - Product-wise Check-In vs Check-Out
    public class ProductWiseMovementChartDto
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int CheckInQuantity { get; set; }
        public int CheckOutQuantity { get; set; }
        public int NetMovement => CheckInQuantity - CheckOutQuantity;
    }

    // Chart data - Inventory Movement Trend over time
    public class InventoryMovementTrendDto
    {
        public DateTime Date { get; set; }
        public int CheckInQuantity { get; set; }
        public int CheckOutQuantity { get; set; }
        public int NetChange => CheckInQuantity - CheckOutQuantity;
    }

    // Chart data - Warehouse Distribution
    public class WarehouseDistributionDto
    {
        public string WarehouseName { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public int UnitCount { get; set; }
        public int Capacity { get; set; }
        public double UtilizationPercentage => Capacity > 0 ? (UnitCount * 100.0) / Capacity : 0;
    }

    // Chart data - Top Moving Products
    public class TopMovingProductDto
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int TotalMovement { get; set; }
        public int CheckInCount { get; set; }
        public int CheckOutCount { get; set; }
    }

    // Combined chart data response
    public class ChartDataDto
    {
        public List<ProductWiseMovementChartDto> ProductWiseMovement { get; set; } = new();
        public List<InventoryMovementTrendDto> InventoryTrend { get; set; } = new();
        public List<WarehouseDistributionDto> WarehouseDistribution { get; set; } = new();
        public List<TopMovingProductDto> TopMovingProducts { get; set; } = new();
    }

    // Export request DTO
    public class ExportReportRequestDto
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int? ProductId { get; set; }
        public int? EmployeeId { get; set; }
        public int? WarehouseId { get; set; }
        public int? RackId { get; set; }
        public string? TransactionType { get; set; }
        public string ReportType { get; set; } = "Transactions"; // "Transactions", "Dashboard", "Charts"
    }

    // Summary Report DTOs
    public class SummaryReportDto
    {
        public int TotalProducts { get; set; }
        public int TotalCheckIns { get; set; }
        public int TotalCheckOuts { get; set; }
        public int TotalEmployees { get; set; }
        public int TotalWarehouses { get; set; }
    }

    // Product Movement Report DTOs
    public class ProductMovementDetailDto
    {
        public string ProductName { get; set; } = string.Empty;
        public int TotalCheckIns { get; set; }
        public int TotalCheckOuts { get; set; }
    }

    public class ProductMovementReportDto
    {
        public List<ProductMovementDetailDto> Products { get; set; } = new();
    }

    // Employee Activity Report DTOs
    public class EmployeeActivityDetailDto
    {
        public string EmployeeName { get; set; } = string.Empty;
        public int TotalTransactions { get; set; }
        public int TotalCheckIns { get; set; }
        public int TotalCheckOuts { get; set; }
    }

    public class EmployeeActivityReportDto
    {
        public List<EmployeeActivityDetailDto> Employees { get; set; } = new();
    }

    // Rack Utilization Report DTOs
    public class RackUtilizationDetailDto
    {
        public string RackName { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public int Occupied { get; set; }
        public int Available => Capacity - Occupied;
    }

    public class RackUtilizationReportDto
    {
        public List<RackUtilizationDetailDto> Racks { get; set; } = new();
    }

    // Warehouse Summary Report DTOs
    public class WarehouseSummaryDetailDto
    {
        public string WarehouseName { get; set; } = string.Empty;
        public int TotalProducts { get; set; }
        public int TotalOccupied { get; set; }
        public int TotalAvailable { get; set; }
    }

    public class WarehouseSummaryReportDto
    {
        public List<WarehouseSummaryDetailDto> Warehouses { get; set; } = new();
    }
}
