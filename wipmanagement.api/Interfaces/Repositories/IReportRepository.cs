using wipmanagement.api.Models;
using wipmanagement.api.DTOs;

namespace wipmanagement.api.Interfaces.Repositories
{
    public interface IReportRepository : IRepository<Report>
    {
        Task<IEnumerable<Report>> GetAllActiveAsync();

        // Queries for building transaction-level reports
        Task<(IEnumerable<CheckIn> CheckIns, int Total)> GetFilteredCheckInsAsync(
            DateTime? dateFrom, DateTime? dateTo, int? productId, int? employeeId, 
            int? warehouseId, int? rackId, int pageNumber = 1, int pageSize = 100);

        Task<(IEnumerable<CheckOut> CheckOuts, int Total)> GetFilteredCheckOutsAsync(
            DateTime? dateFrom, DateTime? dateTo, int? productId, int? employeeId, 
            int? warehouseId, int? rackId, int pageNumber = 1, int pageSize = 100);

        // Queries for dashboard statistics
        Task<int> GetTotalProductsAsync();
        Task<int> GetTotalCheckInsAsync();
        Task<int> GetTotalCheckOutsAsync();
        Task<int> GetApprovedCheckOutsAsync();
        Task<int> GetPendingCheckOutsAsync();
        Task<int> GetRejectedCheckOutsAsync();
        Task<int> GetCurrentInventoryQuantityAsync();
        Task<(int TotalOccupied, int TotalCapacity)> GetWarehouseUtilizationAsync();
        Task<List<(int ProductId, string ProductCode, string ProductName, int Quantity)>> GetLowStockProductsAsync(int thresholdQuantity = 10);

        // Queries for chart data
        Task<List<(string ProductCode, string ProductName, int CheckInQty, int CheckOutQty)>> 
            GetProductWiseMovementAsync(DateTime? dateFrom, DateTime? dateTo);

        Task<List<(DateTime Date, int CheckInQty, int CheckOutQty)>> 
            GetInventoryMovementTrendAsync(DateTime? dateFrom, DateTime? dateTo);

        Task<List<(string WarehouseName, int TotalQuantity, int UnitCount, int Capacity)>> 
            GetWarehouseDistributionAsync();

        Task<List<(string ProductCode, string ProductName, int TotalMovement, int CheckInCount, int CheckOutCount)>> 
            GetTopMovingProductsAsync(int topCount = 10, DateTime? dateFrom = null, DateTime? dateTo = null);

        // Count active items
        Task<int> GetActiveEmployeeCountAsync();
        Task<int> GetActiveWarehouseCountAsync();
        Task<int> GetActiveRackCountAsync();

        // New methods for extended report APIs
        Task<List<(string ProductName, int TotalCheckIns, int TotalCheckOuts)>> GetProductMovementSummaryAsync();
        Task<List<(string EmployeeName, int TotalTransactions, int CheckIns, int CheckOuts)>> GetEmployeeActivitySummaryAsync();
        Task<List<(string RackName, int Capacity, int Occupied)>> GetRackUtilizationSummaryAsync();
        Task<List<(string WarehouseName, int TotalProducts, int TotalOccupied, int TotalAvailable)>> GetWarehouseSummaryAsync();
    }
}
