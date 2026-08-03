using wipmanagement.api.DTOs;

namespace wipmanagement.api.Interfaces.Services
{
    public interface IReportService
    {
        // Original methods
        Task<ReportResponseDto> CreateAsync(ReportCreateDto dto);
        Task<IEnumerable<ReportResponseDto>> GetAllAsync();
        Task<ReportResponseDto?> GetByIdAsync(int id);

        // New enhanced report methods
        Task<PaginatedTransactionReportDto> GetTransactionReportsAsync(ReportFilterDto filter);
        Task<DashboardStatisticsDto> GetDashboardStatisticsAsync();
        Task<ChartDataDto> GetChartDataAsync(DateTime? dateFrom = null, DateTime? dateTo = null);

        // Export functionality
        Task<byte[]> ExportTransactionsToExcelAsync(ReportFilterDto filter);
        Task<byte[]> ExportDashboardToExcelAsync();
        Task<byte[]> ExportTransactionsToPdfAsync(ReportFilterDto filter);
        Task<byte[]> ExportDashboardToPdfAsync();

        // New extended report methods
        Task<SummaryReportDto> GetSummaryAsync();
        Task<ProductMovementReportDto> GetProductMovementAsync();
        Task<EmployeeActivityReportDto> GetEmployeeActivityAsync();
        Task<RackUtilizationReportDto> GetRackUtilizationAsync();
        Task<WarehouseSummaryReportDto> GetWarehouseSummaryAsync();
    }
}
