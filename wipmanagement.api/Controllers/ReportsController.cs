using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using wipmanagement.api.DTOs;
using wipmanagement.api.Interfaces.Services;

namespace wipmanagement.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _service;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(IReportService service, ILogger<ReportsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // Original endpoints
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] ReportCreateDto dto)
        {
            var res = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = res.ReportId }, res);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var res = await _service.GetAllAsync();
            return Ok(res);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _service.GetByIdAsync(id);
            if (res == null) return NotFound();
            return Ok(res);
        }

        // Enhanced endpoints

        /// <summary>
        /// Get transaction-level reports with optional filtering and pagination
        /// </summary>
        /// <param name="dateFrom">Filter from date (UTC)</param>
        /// <param name="dateTo">Filter to date (UTC)</param>
        /// <param name="productId">Filter by product ID</param>
        /// <param name="employeeId">Filter by employee ID</param>
        /// <param name="warehouseId">Filter by warehouse ID</param>
        /// <param name="rackId">Filter by rack ID</param>
        /// <param name="transactionType">Filter by transaction type (CheckIn/CheckOut)</param>
        /// <param name="pageNumber">Page number (default 1)</param>
        /// <param name="pageSize">Page size (default 100)</param>
        [HttpGet("transactions")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetTransactionReports(
            [FromQuery] DateTime? dateFrom,
            [FromQuery] DateTime? dateTo,
            [FromQuery] int? productId,
            [FromQuery] int? employeeId,
            [FromQuery] int? warehouseId,
            [FromQuery] int? rackId,
            [FromQuery] string? transactionType,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 100)
        {
            try
            {
                var filter = new ReportFilterDto
                {
                    DateFrom = dateFrom,
                    DateTo = dateTo,
                    ProductId = productId,
                    EmployeeId = employeeId,
                    WarehouseId = warehouseId,
                    RackId = rackId,
                    TransactionType = transactionType,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                var result = await _service.GetTransactionReportsAsync(filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transaction reports");
                return StatusCode(500, new { message = "Error retrieving transaction reports" });
            }
        }

        /// <summary>
        /// Get dashboard statistics including totals, inventory, utilization, and low stock products
        /// </summary>
        [HttpGet("dashboard")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDashboardStatistics()
        {
            try
            {
                var stats = await _service.GetDashboardStatisticsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving dashboard statistics");
                return StatusCode(500, new { message = "Error retrieving dashboard statistics" });
            }
        }

        /// <summary>
        /// Get chart data for various analyses including product-wise movement, inventory trends, warehouse distribution, and top moving products
        /// </summary>
        /// <param name="dateFrom">Filter from date (UTC)</param>
        /// <param name="dateTo">Filter to date (UTC)</param>
        [HttpGet("charts")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetChartData(
            [FromQuery] DateTime? dateFrom,
            [FromQuery] DateTime? dateTo)
        {
            try
            {
                var chartData = await _service.GetChartDataAsync(dateFrom, dateTo);
                return Ok(chartData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving chart data");
                return StatusCode(500, new { message = "Error retrieving chart data" });
            }
        }

        /// <summary>
        /// Export transaction reports to Excel
        /// </summary>
        [HttpPost("export/excel")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExportTransactionsToExcel([FromBody] ExportReportRequestDto request)
        {
            try
            {
                var filter = new ReportFilterDto
                {
                    DateFrom = request.DateFrom,
                    DateTo = request.DateTo,
                    ProductId = request.ProductId,
                    EmployeeId = request.EmployeeId,
                    WarehouseId = request.WarehouseId,
                    RackId = request.RackId,
                    TransactionType = request.TransactionType
                };

                byte[] fileBytes;

                if (request.ReportType == "Dashboard")
                {
                    fileBytes = await _service.ExportDashboardToExcelAsync();
                }
                else
                {
                    fileBytes = await _service.ExportTransactionsToExcelAsync(filter);
                }

                return File(fileBytes, "text/csv",
                    $"Report_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv");
            }
            catch (NotImplementedException)
            {
                return StatusCode(501, new { message = "Excel export requires EPPlus package to be installed" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting to Excel");
                return StatusCode(500, new { message = "Error exporting to Excel" });
            }
        }

        /// <summary>
        /// Export transaction reports to PDF
        /// </summary>
        [HttpPost("export/pdf")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExportTransactionsToPdf([FromBody] ExportReportRequestDto request)
        {
            try
            {
                var filter = new ReportFilterDto
                {
                    DateFrom = request.DateFrom,
                    DateTo = request.DateTo,
                    ProductId = request.ProductId,
                    EmployeeId = request.EmployeeId,
                    WarehouseId = request.WarehouseId,
                    RackId = request.RackId,
                    TransactionType = request.TransactionType
                };

                byte[] fileBytes;

                if (request.ReportType == "Dashboard")
                {
                    fileBytes = await _service.ExportDashboardToPdfAsync();
                }
                else
                {
                    fileBytes = await _service.ExportTransactionsToPdfAsync(filter);
                }

                return File(fileBytes, "application/pdf",
                    $"Report_{DateTime.UtcNow:yyyyMMdd_HHmmss}.pdf");
            }
            catch (NotImplementedException)
            {
                return StatusCode(501, new { message = "PDF export requires iText7 package to be installed" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting to PDF");
                return StatusCode(500, new { message = "Error exporting to PDF" });
            }
        }

        /// <summary>
        /// Get overall system summary: total products, check-ins, check-outs, employees, warehouses
        /// </summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetSummary()
        {
            try
            {
                var summary = await _service.GetSummaryAsync();
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving summary report");
                return StatusCode(500, new { message = "Error retrieving summary report" });
            }
        }

        /// <summary>
        /// Get product movement report: product-wise check-ins and check-outs
        /// </summary>
        [HttpGet("productMovement")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetProductMovement()
        {
            try
            {
                var productMovement = await _service.GetProductMovementAsync();
                return Ok(productMovement);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving product movement report");
                return StatusCode(500, new { message = "Error retrieving product movement report" });
            }
        }

        /// <summary>
        /// Get employee activity report: employee-wise transaction details
        /// </summary>
        [HttpGet("employeeActivity")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetEmployeeActivity()
        {
            try
            {
                var employeeActivity = await _service.GetEmployeeActivityAsync();
                return Ok(employeeActivity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employee activity report");
                return StatusCode(500, new { message = "Error retrieving employee activity report" });
            }
        }

        /// <summary>
        /// Get rack utilization report: rack-wise capacity and occupancy
        /// </summary>
        [HttpGet("rackUtilization")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetRackUtilization()
        {
            try
            {
                var rackUtilization = await _service.GetRackUtilizationAsync();
                return Ok(rackUtilization);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving rack utilization report");
                return StatusCode(500, new { message = "Error retrieving rack utilization report" });
            }
        }

        /// <summary>
        /// Get warehouse summary report: warehouse-wise product counts and capacity
        /// </summary>
        [HttpGet("warehouseSummary")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetWarehouseSummary()
        {
            try
            {
                var warehouseSummary = await _service.GetWarehouseSummaryAsync();
                return Ok(warehouseSummary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving warehouse summary report");
                return StatusCode(500, new { message = "Error retrieving warehouse summary report" });
            }
        }
    }
}
