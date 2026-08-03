using System.Text.Json;
using wipmanagement.api.DTOs;
using wipmanagement.api.Interfaces.Repositories;
using wipmanagement.api.Interfaces.Services;
using wipmanagement.api.Models;

namespace wipmanagement.api.Services
{
    public class ReportService : IReportService
    {
        private readonly IReportRepository _repo;

        public ReportService(IReportRepository repo)
        {
            _repo = repo;
        }

        public async Task<ReportResponseDto> CreateAsync(ReportCreateDto dto)
        {
            var r = new Report { Title = dto.Title, JsonPayload = dto.JsonPayload, GeneratedByEmployeeId = dto.GeneratedByEmployeeId };
            await _repo.AddAsync(r);
            await _repo.SaveChangesAsync();
            return new ReportResponseDto { ReportId = r.ReportId, Title = r.Title, JsonPayload = r.JsonPayload, CreatedAt = r.CreatedAt, GeneratedByEmployeeId = r.GeneratedByEmployeeId };
        }

        public async Task<IEnumerable<ReportResponseDto>> GetAllAsync()
        {
            var list = await _repo.GetAllActiveAsync();
            return list.Select(r => new ReportResponseDto { ReportId = r.ReportId, Title = r.Title, JsonPayload = r.JsonPayload, CreatedAt = r.CreatedAt, GeneratedByEmployeeId = r.GeneratedByEmployeeId });
        }

        public async Task<ReportResponseDto?> GetByIdAsync(int id)
        {
            var r = await _repo.GetByIdAsync(id);
            if (r == null || r.IsDeleted) return null;
            return new ReportResponseDto { ReportId = r.ReportId, Title = r.Title, JsonPayload = r.JsonPayload, CreatedAt = r.CreatedAt, GeneratedByEmployeeId = r.GeneratedByEmployeeId };
        }

        // Enhanced report methods
        public async Task<PaginatedTransactionReportDto> GetTransactionReportsAsync(ReportFilterDto filter)
        {
            var result = new PaginatedTransactionReportDto();
            var transactionDetails = new List<TransactionReportDetailDto>();

            if (filter.TransactionType != "CheckOut")
            {
                // Get CheckIn transactions
                var (checkIns, total) = await _repo.GetFilteredCheckInsAsync(
                    filter.DateFrom, filter.DateTo, filter.ProductId, filter.EmployeeId,
                    filter.WarehouseId, filter.RackId, filter.PageNumber, filter.PageSize);

                transactionDetails.AddRange(checkIns.Select(ci => new TransactionReportDetailDto
                {
                    TransactionId = ci.CheckInId,
                    DateTime = ci.Timestamp,
                    EmployeeName = ci.Employee?.Name ?? "Unknown",
                    EmployeeCode = ci.Employee?.EmployeeCode ?? "Unknown",
                    ProductName = ci.WipInventory?.Product?.Name ?? "Unknown",
                    ProductCode = ci.WipInventory?.Product?.ProductCode ?? "Unknown",
                    Warehouse = ci.WipInventory?.Rack?.Warehouse?.Name ?? "Unknown",
                    RackCode = ci.WipInventory?.Rack?.RackCode ?? "Unknown",
                    TransactionType = "CheckIn",
                    Quantity = ci.Quantity,
                    Status = "Completed"
                }));

                result.TotalCount = total;
            }

            if (filter.TransactionType != "CheckIn")
            {
                // Get CheckOut transactions
                var (checkOuts, total) = await _repo.GetFilteredCheckOutsAsync(
                    filter.DateFrom, filter.DateTo, filter.ProductId, filter.EmployeeId,
                    filter.WarehouseId, filter.RackId, filter.PageNumber, filter.PageSize);

                transactionDetails.AddRange(checkOuts.Select(co => new TransactionReportDetailDto
                {
                    TransactionId = co.CheckOutId,
                    DateTime = co.Timestamp,
                    EmployeeName = co.Employee?.Name ?? "Unknown",
                    EmployeeCode = co.Employee?.EmployeeCode ?? "Unknown",
                    ProductName = co.WipInventory?.Product?.Name ?? "Unknown",
                    ProductCode = co.WipInventory?.Product?.ProductCode ?? "Unknown",
                    Warehouse = co.WipInventory?.Rack?.Warehouse?.Name ?? "Unknown",
                    RackCode = co.WipInventory?.Rack?.RackCode ?? "Unknown",
                    TransactionType = "CheckOut",
                    Quantity = co.Quantity,
                    Status = co.Status ?? "Pending"
                }));

                result.TotalCount = total;
            }

            // Sort by date descending and apply pagination if needed
            result.Data = transactionDetails
                .OrderByDescending(t => t.DateTime)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToList();

            result.PageNumber = filter.PageNumber;
            result.PageSize = filter.PageSize;

            return result;
        }

        public async Task<DashboardStatisticsDto> GetDashboardStatisticsAsync()
        {
            var stats = new DashboardStatisticsDto();

            // Basic statistics
            stats.TotalProducts = await _repo.GetTotalProductsAsync();
            stats.TotalCheckIns = await _repo.GetTotalCheckInsAsync();
            stats.TotalCheckOuts = await _repo.GetTotalCheckOutsAsync();
            stats.ApprovedCheckOuts = await _repo.GetApprovedCheckOutsAsync();
            stats.PendingCheckOuts = await _repo.GetPendingCheckOutsAsync();
            stats.RejectedCheckOuts = await _repo.GetRejectedCheckOutsAsync();
            stats.CurrentInventoryQuantity = await _repo.GetCurrentInventoryQuantityAsync();

            // Warehouse utilization
            var (occupied, capacity) = await _repo.GetWarehouseUtilizationAsync();
            stats.WarehouseUtilizationPercentage = capacity > 0 ? (occupied * 100.0) / capacity : 0;

            // Count of entities
            stats.EmployeesCount = await _repo.GetActiveEmployeeCountAsync();
            stats.WarehousesCount = await _repo.GetActiveWarehouseCountAsync();
            stats.RacksCount = await _repo.GetActiveRackCountAsync();

            // Low stock products
            var lowStockData = await _repo.GetLowStockProductsAsync(10); // Threshold of 10 units
            stats.LowStockProducts = lowStockData
                .Select(p => new LowStockProductDto
                {
                    ProductId = p.ProductId,
                    ProductCode = p.ProductCode,
                    ProductName = p.ProductName,
                    CurrentQuantity = p.Quantity,
                    ThresholdQuantity = 10
                })
                .ToList();

            return stats;
        }

        public async Task<ChartDataDto> GetChartDataAsync(DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            var chartData = new ChartDataDto();

            // Product-wise movement
            var productWiseData = await _repo.GetProductWiseMovementAsync(dateFrom, dateTo);
            chartData.ProductWiseMovement = productWiseData
                .Select(p => new ProductWiseMovementChartDto
                {
                    ProductCode = p.ProductCode,
                    ProductName = p.ProductName,
                    CheckInQuantity = p.CheckInQty,
                    CheckOutQuantity = p.CheckOutQty
                })
                .ToList();

            // Inventory movement trend
            var trendData = await _repo.GetInventoryMovementTrendAsync(dateFrom, dateTo);
            chartData.InventoryTrend = trendData
                .Select(t => new InventoryMovementTrendDto
                {
                    Date = t.Date,
                    CheckInQuantity = t.CheckInQty,
                    CheckOutQuantity = t.CheckOutQty
                })
                .ToList();

            // Warehouse distribution
            var warehouseData = await _repo.GetWarehouseDistributionAsync();
            chartData.WarehouseDistribution = warehouseData
                .Select(w => new WarehouseDistributionDto
                {
                    WarehouseName = w.WarehouseName,
                    TotalQuantity = w.TotalQuantity,
                    UnitCount = w.UnitCount,
                    Capacity = w.Capacity
                })
                .ToList();

            // Top moving products
            var topMovingData = await _repo.GetTopMovingProductsAsync(10, dateFrom, dateTo);
            chartData.TopMovingProducts = topMovingData
                .Select(t => new TopMovingProductDto
                {
                    ProductCode = t.ProductCode,
                    ProductName = t.ProductName,
                    TotalMovement = t.TotalMovement,
                    CheckInCount = t.CheckInCount,
                    CheckOutCount = t.CheckOutCount
                })
                .ToList();

            return chartData;
        }

        public async Task<byte[]> ExportTransactionsToExcelAsync(ReportFilterDto filter)
        {
            var reportData = await GetTransactionReportsAsync(filter);
            return GenerateExcelFromTransactions(reportData.Data);
        }

        public async Task<byte[]> ExportDashboardToExcelAsync()
        {
            var stats = await GetDashboardStatisticsAsync();
            return GenerateExcelFromDashboard(stats);
        }

        public async Task<byte[]> ExportTransactionsToPdfAsync(ReportFilterDto filter)
        {
            var reportData = await GetTransactionReportsAsync(filter);
            return GeneratePdfFromTransactions(reportData.Data);
        }

        public async Task<byte[]> ExportDashboardToPdfAsync()
        {
            var stats = await GetDashboardStatisticsAsync();
            return GeneratePdfFromDashboard(stats);
        }

        // Helper methods for Excel export (requires EPPlus package)
        private byte[] GenerateExcelFromTransactions(List<TransactionReportDetailDto> transactions)
        {
            try
            {
                // Create a CSV representation since EPPlus is not installed
                var csv = new System.Text.StringBuilder();
                csv.AppendLine("Transaction ID,Date & Time,Employee Code,Employee Name,Product Code,Product Name,Warehouse,Rack,Transaction Type,Quantity,Status");

                foreach (var transaction in transactions)
                {
                    csv.AppendLine($"\"{transaction.TransactionId}\",\"{transaction.DateTime:yyyy-MM-dd HH:mm:ss}\",\"{transaction.EmployeeCode}\",\"{transaction.EmployeeName}\",\"{transaction.ProductCode}\",\"{transaction.ProductName}\",\"{transaction.Warehouse}\",\"{transaction.RackCode}\",\"{transaction.TransactionType}\",\"{transaction.Quantity}\",\"{transaction.Status}\"");
                }

                return System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error generating Excel export. Ensure EPPlus package is installed.", ex);
            }
        }

        private byte[] GenerateExcelFromDashboard(DashboardStatisticsDto stats)
        {
            try
            {
                // Create a CSV representation since EPPlus is not installed
                var csv = new System.Text.StringBuilder();
                csv.AppendLine("Metric,Value");
                csv.AppendLine($"Total Products,{stats.TotalProducts}");
                csv.AppendLine($"Total Check-Ins,{stats.TotalCheckIns}");
                csv.AppendLine($"Total Check-Outs,{stats.TotalCheckOuts}");
                csv.AppendLine($"Approved Check-Outs,{stats.ApprovedCheckOuts}");
                csv.AppendLine($"Pending Check-Outs,{stats.PendingCheckOuts}");
                csv.AppendLine($"Rejected Check-Outs,{stats.RejectedCheckOuts}");
                csv.AppendLine($"Current Inventory Quantity,{stats.CurrentInventoryQuantity}");
                csv.AppendLine($"Warehouse Utilization %,{stats.WarehouseUtilizationPercentage:F2}%");
                csv.AppendLine($"Total Employees,{stats.EmployeesCount}");
                csv.AppendLine($"Total Warehouses,{stats.WarehousesCount}");
                csv.AppendLine($"Total Racks,{stats.RacksCount}");

                if (stats.LowStockProducts.Any())
                {
                    csv.AppendLine("");
                    csv.AppendLine("Product Code,Product Name,Current Quantity,Threshold");
                    foreach (var product in stats.LowStockProducts)
                    {
                        csv.AppendLine($"\"{product.ProductCode}\",\"{product.ProductName}\",{product.CurrentQuantity},{product.ThresholdQuantity}");
                    }
                }

                return System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error generating Excel export. Ensure EPPlus package is installed.", ex);
            }
        }

        // Helper methods for PDF export (requires iText7 package)
        private byte[] GeneratePdfFromTransactions(List<TransactionReportDetailDto> transactions)
        {
            try
            {
                // Create a text-based representation since iText7 is not installed
                var text = new System.Text.StringBuilder();
                text.AppendLine("TRANSACTION REPORT");
                text.AppendLine($"Generated on: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
                text.AppendLine(new string('=', 120));
                text.AppendLine();

                // Format as fixed-width columns
                text.AppendLine(string.Format("{0,-10} {1,-19} {2,-15} {3,-20} {4,-15} {5,-20} {6,-20} {7,-10} {8,-15} {9,-10} {10,-12}",
                    "Trans ID", "Date & Time", "Emp Code", "Employee Name", "Prod Code", "Product Name", "Warehouse", "Rack", "Type", "Qty", "Status"));
                text.AppendLine(new string('-', 120));

                foreach (var transaction in transactions)
                {
                    text.AppendLine(string.Format("{0,-10} {1,-19} {2,-15} {3,-20} {4,-15} {5,-20} {6,-20} {7,-10} {8,-15} {9,-10} {10,-12}",
                        transaction.TransactionId,
                        transaction.DateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        transaction.EmployeeCode,
                        transaction.EmployeeName.Substring(0, Math.Min(20, transaction.EmployeeName.Length)),
                        transaction.ProductCode,
                        transaction.ProductName.Substring(0, Math.Min(20, transaction.ProductName.Length)),
                        transaction.Warehouse.Substring(0, Math.Min(20, transaction.Warehouse.Length)),
                        transaction.RackCode,
                        transaction.TransactionType,
                        transaction.Quantity,
                        transaction.Status));
                }

                return System.Text.Encoding.UTF8.GetBytes(text.ToString());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error generating PDF export. Ensure iText7 package is installed.", ex);
            }
        }

        private byte[] GeneratePdfFromDashboard(DashboardStatisticsDto stats)
        {
            try
            {
                // Create a text-based representation since iText7 is not installed
                var text = new System.Text.StringBuilder();
                text.AppendLine("DASHBOARD REPORT");
                text.AppendLine($"Generated on: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
                text.AppendLine(new string('=', 50));
                text.AppendLine();

                text.AppendLine("SUMMARY STATISTICS");
                text.AppendLine(new string('-', 50));
                text.AppendLine($"Total Products: {stats.TotalProducts}");
                text.AppendLine($"Total Check-Ins: {stats.TotalCheckIns}");
                text.AppendLine($"Total Check-Outs: {stats.TotalCheckOuts}");
                text.AppendLine($"Approved Check-Outs: {stats.ApprovedCheckOuts}");
                text.AppendLine($"Pending Check-Outs: {stats.PendingCheckOuts}");
                text.AppendLine($"Rejected Check-Outs: {stats.RejectedCheckOuts}");
                text.AppendLine($"Current Inventory Quantity: {stats.CurrentInventoryQuantity}");
                text.AppendLine($"Warehouse Utilization: {stats.WarehouseUtilizationPercentage:F2}%");
                text.AppendLine($"Total Employees: {stats.EmployeesCount}");
                text.AppendLine($"Total Warehouses: {stats.WarehousesCount}");
                text.AppendLine($"Total Racks: {stats.RacksCount}");
                text.AppendLine();

                if (stats.LowStockProducts.Any())
                {
                    text.AppendLine("LOW STOCK PRODUCTS");
                    text.AppendLine(new string('-', 50));
                    text.AppendLine(string.Format("{0,-15} {1,-25} {2,-10} {3,-10}",
                        "Product Code", "Product Name", "Current", "Threshold"));
                    text.AppendLine(new string('-', 50));

                    foreach (var product in stats.LowStockProducts)
                    {
                        text.AppendLine(string.Format("{0,-15} {1,-25} {2,-10} {3,-10}",
                            product.ProductCode,
                            product.ProductName.Substring(0, Math.Min(25, product.ProductName.Length)),
                            product.CurrentQuantity,
                            product.ThresholdQuantity));
                    }
                }

                return System.Text.Encoding.UTF8.GetBytes(text.ToString());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error generating PDF export. Ensure iText7 package is installed.", ex);
            }
        }

        // New methods for extended report APIs
        public async Task<SummaryReportDto> GetSummaryAsync()
        {
            var summary = new SummaryReportDto
            {
                TotalProducts = await _repo.GetTotalProductsAsync(),
                TotalCheckIns = await _repo.GetTotalCheckInsAsync(),
                TotalCheckOuts = await _repo.GetTotalCheckOutsAsync(),
                TotalEmployees = await _repo.GetActiveEmployeeCountAsync(),
                TotalWarehouses = await _repo.GetActiveWarehouseCountAsync()
            };

            return summary;
        }

        public async Task<ProductMovementReportDto> GetProductMovementAsync()
        {
            var productMovement = new ProductMovementReportDto();
            var data = await _repo.GetProductMovementSummaryAsync();

            productMovement.Products = data
                .Select(p => new ProductMovementDetailDto
                {
                    ProductName = p.ProductName,
                    TotalCheckIns = p.TotalCheckIns,
                    TotalCheckOuts = p.TotalCheckOuts
                })
                .OrderBy(p => p.ProductName)
                .ToList();

            return productMovement;
        }

        public async Task<EmployeeActivityReportDto> GetEmployeeActivityAsync()
        {
            var employeeActivity = new EmployeeActivityReportDto();
            var data = await _repo.GetEmployeeActivitySummaryAsync();

            employeeActivity.Employees = data
                .Select(e => new EmployeeActivityDetailDto
                {
                    EmployeeName = e.EmployeeName,
                    TotalTransactions = e.TotalTransactions,
                    TotalCheckIns = e.CheckIns,
                    TotalCheckOuts = e.CheckOuts
                })
                .OrderBy(e => e.EmployeeName)
                .ToList();

            return employeeActivity;
        }

        public async Task<RackUtilizationReportDto> GetRackUtilizationAsync()
        {
            var rackUtilization = new RackUtilizationReportDto();
            var data = await _repo.GetRackUtilizationSummaryAsync();

            rackUtilization.Racks = data
                .Select(r => new RackUtilizationDetailDto
                {
                    RackName = r.RackName,
                    Capacity = r.Capacity,
                    Occupied = r.Occupied
                })
                .OrderBy(r => r.RackName)
                .ToList();

            return rackUtilization;
        }

        public async Task<WarehouseSummaryReportDto> GetWarehouseSummaryAsync()
        {
            var warehouseSummary = new WarehouseSummaryReportDto();
            var data = await _repo.GetWarehouseSummaryAsync();

            warehouseSummary.Warehouses = data
                .Select(w => new WarehouseSummaryDetailDto
                {
                    WarehouseName = w.WarehouseName,
                    TotalProducts = w.TotalProducts,
                    TotalOccupied = w.TotalOccupied,
                    TotalAvailable = w.TotalAvailable
                })
                .OrderBy(w => w.WarehouseName)
                .ToList();

            return warehouseSummary;
        }
    }
}
