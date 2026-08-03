using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Data;
using wipmanagement.api.Interfaces.Repositories;
using wipmanagement.api.Models;

namespace wipmanagement.api.Repositories
{
    public class ReportRepository : Repository<Report>, IReportRepository
    {
        public ReportRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Report>> GetAllActiveAsync()
        {
            return await _dbSet.Where(r => !r.IsDeleted).ToListAsync();
        }

        public async Task<(IEnumerable<CheckIn> CheckIns, int Total)> GetFilteredCheckInsAsync(
            DateTime? dateFrom, DateTime? dateTo, int? productId, int? employeeId,
            int? warehouseId, int? rackId, int pageNumber = 1, int pageSize = 100)
        {
            var query = _context.CheckIns.AsQueryable();

            // Include related entities
            query = query.Include(c => c.Employee)
                         .Include(c => c.WipInventory)
                         .ThenInclude(w => w.Product)
                         .Include(c => c.WipInventory)
                         .ThenInclude(w => w.Rack)
                         .ThenInclude(r => r.Warehouse);

            // Apply date filters
            if (dateFrom.HasValue)
                query = query.Where(c => c.Timestamp >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(c => c.Timestamp <= dateTo.Value);

            // Apply product filter
            if (productId.HasValue)
                query = query.Where(c => c.WipInventory.ProductId == productId.Value);

            // Apply employee filter
            if (employeeId.HasValue)
                query = query.Where(c => c.EmployeeId == employeeId.Value);

            // Apply warehouse filter
            if (warehouseId.HasValue)
                query = query.Where(c => c.WipInventory.Rack.WarehouseId == warehouseId.Value);

            // Apply rack filter
            if (rackId.HasValue)
                query = query.Where(c => c.WipInventory.RackId == rackId.Value);

            var total = await query.CountAsync();

            var checkIns = await query
                .OrderByDescending(c => c.Timestamp)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (checkIns, total);
        }

        public async Task<(IEnumerable<CheckOut> CheckOuts, int Total)> GetFilteredCheckOutsAsync(
            DateTime? dateFrom, DateTime? dateTo, int? productId, int? employeeId,
            int? warehouseId, int? rackId, int pageNumber = 1, int pageSize = 100)
        {
            var query = _context.CheckOuts.AsQueryable();

            // Include related entities
            query = query.Include(c => c.Employee)
                         .Include(c => c.WipInventory)
                         .ThenInclude(w => w.Product)
                         .Include(c => c.WipInventory)
                         .ThenInclude(w => w.Rack)
                         .ThenInclude(r => r.Warehouse);

            // Apply date filters
            if (dateFrom.HasValue)
                query = query.Where(c => c.Timestamp >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(c => c.Timestamp <= dateTo.Value);

            // Apply product filter
            if (productId.HasValue)
                query = query.Where(c => c.WipInventory.ProductId == productId.Value);

            // Apply employee filter
            if (employeeId.HasValue)
                query = query.Where(c => c.EmployeeId == employeeId.Value);

            // Apply warehouse filter
            if (warehouseId.HasValue)
                query = query.Where(c => c.WipInventory.Rack.WarehouseId == warehouseId.Value);

            // Apply rack filter
            if (rackId.HasValue)
                query = query.Where(c => c.WipInventory.RackId == rackId.Value);

            var total = await query.CountAsync();

            var checkOuts = await query
                .OrderByDescending(c => c.Timestamp)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (checkOuts, total);
        }

        public async Task<int> GetTotalProductsAsync()
        {
            return await _context.Products.Where(p => !p.IsDeleted).CountAsync();
        }

        public async Task<int> GetTotalCheckInsAsync()
        {
            return await _context.CheckIns.CountAsync();
        }

        public async Task<int> GetTotalCheckOutsAsync()
        {
            return await _context.CheckOuts.CountAsync();
        }

        public async Task<int> GetApprovedCheckOutsAsync()
        {
            return await _context.CheckOuts.Where(c => c.Status == "Approved").CountAsync();
        }

        public async Task<int> GetPendingCheckOutsAsync()
        {
            return await _context.CheckOuts.Where(c => c.Status == "Pending").CountAsync();
        }

        public async Task<int> GetRejectedCheckOutsAsync()
        {
            return await _context.CheckOuts.Where(c => c.Status == "Rejected").CountAsync();
        }

        public async Task<int> GetCurrentInventoryQuantityAsync()
        {
            return await _context.WipInventories
                .Where(w => !w.IsDeleted)
                .SumAsync(w => w.Quantity);
        }

        public async Task<(int TotalOccupied, int TotalCapacity)> GetWarehouseUtilizationAsync()
        {
            var racks = await _context.Racks
                .Where(r => !r.IsDeleted)
                .Select(r => new { r.Occupied, r.Capacity })
                .ToListAsync();

            int totalOccupied = racks.Sum(r => r.Occupied);
            int totalCapacity = racks.Sum(r => r.Capacity);

            return (totalOccupied, totalCapacity);
        }

        public async Task<List<(int ProductId, string ProductCode, string ProductName, int Quantity)>> GetLowStockProductsAsync(int thresholdQuantity = 10)
        {
            return await _context.WipInventories
                .Where(w => !w.IsDeleted && w.Quantity < thresholdQuantity)
                .Include(w => w.Product)
                .Select(w => new ValueTuple<int, string, string, int>(
                    w.ProductId,
                    w.Product.ProductCode,
                    w.Product.Name,
                    w.Quantity))
                .Distinct()
                .ToListAsync();
        }

        public async Task<List<(string ProductCode, string ProductName, int CheckInQty, int CheckOutQty)>> 
            GetProductWiseMovementAsync(DateTime? dateFrom, DateTime? dateTo)
        {
            var checkIns = _context.CheckIns.AsQueryable();
            var checkOuts = _context.CheckOuts.AsQueryable();

            if (dateFrom.HasValue)
            {
                checkIns = checkIns.Where(c => c.Timestamp >= dateFrom.Value);
                checkOuts = checkOuts.Where(c => c.Timestamp >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                checkIns = checkIns.Where(c => c.Timestamp <= dateTo.Value);
                checkOuts = checkOuts.Where(c => c.Timestamp <= dateTo.Value);
            }

            var checkInData = await checkIns
                .Include(c => c.WipInventory)
                .ThenInclude(w => w.Product)
                .GroupBy(c => new { c.WipInventory.Product.ProductCode, c.WipInventory.Product.Name })
                .Select(g => new { g.Key.ProductCode, g.Key.Name, CheckInQty = g.Sum(c => c.Quantity) })
                .ToListAsync();

            var checkOutData = await checkOuts
                .Include(c => c.WipInventory)
                .ThenInclude(w => w.Product)
                .GroupBy(c => new { c.WipInventory.Product.ProductCode, c.WipInventory.Product.Name })
                .Select(g => new { g.Key.ProductCode, g.Key.Name, CheckOutQty = g.Sum(c => c.Quantity) })
                .ToListAsync();

            var result = checkInData
                .Select(ci => (
                    ci.ProductCode,
                    ci.Name,
                    ci.CheckInQty,
                    checkOutData.FirstOrDefault(co => co.ProductCode == ci.ProductCode)?.CheckOutQty ?? 0
                ))
                .Union(checkOutData
                    .Where(co => !checkInData.Any(ci => ci.ProductCode == co.ProductCode))
                    .Select(co => (co.ProductCode, co.Name, 0, co.CheckOutQty)))
                .ToList();

            return result;
        }

        public async Task<List<(DateTime Date, int CheckInQty, int CheckOutQty)>> 
            GetInventoryMovementTrendAsync(DateTime? dateFrom, DateTime? dateTo)
        {
            var checkIns = await _context.CheckIns
                .Where(c => (dateFrom == null || c.Timestamp >= dateFrom.Value) &&
                           (dateTo == null || c.Timestamp <= dateTo.Value))
                .GroupBy(c => c.Timestamp.Date)
                .Select(g => new { Date = g.Key, CheckInQty = g.Sum(c => c.Quantity) })
                .ToListAsync();

            var checkOuts = await _context.CheckOuts
                .Where(c => (dateFrom == null || c.Timestamp >= dateFrom.Value) &&
                           (dateTo == null || c.Timestamp <= dateTo.Value))
                .GroupBy(c => c.Timestamp.Date)
                .Select(g => new { Date = g.Key, CheckOutQty = g.Sum(c => c.Quantity) })
                .ToListAsync();

            var allDates = checkIns.Select(c => c.Date)
                .Union(checkOuts.Select(c => c.Date))
                .OrderBy(d => d)
                .ToList();

            var result = allDates
                .Select(date => (
                    date,
                    CheckInQty: checkIns.FirstOrDefault(c => c.Date == date)?.CheckInQty ?? 0,
                    CheckOutQty: checkOuts.FirstOrDefault(c => c.Date == date)?.CheckOutQty ?? 0
                ))
                .ToList();

            return result;
        }

        public async Task<List<(string WarehouseName, int TotalQuantity, int UnitCount, int Capacity)>> 
            GetWarehouseDistributionAsync()
        {
            var result = await _context.Warehouses
                .Where(w => !w.IsDeleted)
                .Select(w => new
                {
                    w.Name,
                    TotalQuantity = w.Racks
                        .Where(r => !r.IsDeleted)
                        .SelectMany(r => r.WipInventories.Where(wi => !wi.IsDeleted))
                        .Sum(wi => wi.Quantity),
                    UnitCount = w.Racks
                        .Where(r => !r.IsDeleted)
                        .Sum(r => r.Occupied),
                    Capacity = w.Racks
                        .Where(r => !r.IsDeleted)
                        .Sum(r => r.Capacity)
                })
                .ToListAsync();

            return result
                .Select(r => (r.Name, r.TotalQuantity, r.UnitCount, r.Capacity))
                .ToList();
        }

        public async Task<List<(string ProductCode, string ProductName, int TotalMovement, int CheckInCount, int CheckOutCount)>> 
            GetTopMovingProductsAsync(int topCount = 10, DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            var checkIns = await _context.CheckIns
                .Where(c => (dateFrom == null || c.Timestamp >= dateFrom.Value) &&
                           (dateTo == null || c.Timestamp <= dateTo.Value))
                .Include(c => c.WipInventory)
                .ThenInclude(w => w.Product)
                .GroupBy(c => new { c.WipInventory.Product.ProductCode, c.WipInventory.Product.Name })
                .Select(g => new { g.Key.ProductCode, g.Key.Name, CheckInQty = g.Sum(c => c.Quantity) })
                .ToListAsync();

            var checkOuts = await _context.CheckOuts
                .Where(c => (dateFrom == null || c.Timestamp >= dateFrom.Value) &&
                           (dateTo == null || c.Timestamp <= dateTo.Value))
                .Include(c => c.WipInventory)
                .ThenInclude(w => w.Product)
                .GroupBy(c => new { c.WipInventory.Product.ProductCode, c.WipInventory.Product.Name })
                .Select(g => new { g.Key.ProductCode, g.Key.Name, CheckOutQty = g.Sum(c => c.Quantity) })
                .ToListAsync();

            var result = checkIns
                .Select(ci => (
                    ci.ProductCode,
                    ci.Name,
                    TotalMovement: ci.CheckInQty + (checkOuts.FirstOrDefault(co => co.ProductCode == ci.ProductCode)?.CheckOutQty ?? 0),
                    CheckInCount: ci.CheckInQty,
                    CheckOutCount: checkOuts.FirstOrDefault(co => co.ProductCode == ci.ProductCode)?.CheckOutQty ?? 0
                ))
                .Union(checkOuts
                    .Where(co => !checkIns.Any(ci => ci.ProductCode == co.ProductCode))
                    .Select(co => (co.ProductCode, co.Name, TotalMovement: co.CheckOutQty, CheckInCount: 0, CheckOutCount: co.CheckOutQty)))
                .OrderByDescending(r => r.TotalMovement)
                .Take(topCount)
                .ToList();

            return result;
        }

        public async Task<int> GetActiveEmployeeCountAsync()
        {
            return await _context.Employees.Where(e => e.IsActive).CountAsync();
        }

        public async Task<int> GetActiveWarehouseCountAsync()
        {
            return await _context.Warehouses.Where(w => !w.IsDeleted).CountAsync();
        }

        public async Task<int> GetActiveRackCountAsync()
        {
            return await _context.Racks.Where(r => !r.IsDeleted).CountAsync();
        }

        // New methods for extended report APIs
        public async Task<List<(string ProductName, int TotalCheckIns, int TotalCheckOuts)>> GetProductMovementSummaryAsync()
        {
            var checkInData = await _context.CheckIns
                .Include(c => c.WipInventory)
                .ThenInclude(w => w.Product)
                .GroupBy(c => c.WipInventory.Product.Name)
                .Select(g => new { ProductName = g.Key, CheckInQty = g.Sum(c => c.Quantity) })
                .ToListAsync();

            var checkOutData = await _context.CheckOuts
                .Include(c => c.WipInventory)
                .ThenInclude(w => w.Product)
                .GroupBy(c => c.WipInventory.Product.Name)
                .Select(g => new { ProductName = g.Key, CheckOutQty = g.Sum(c => c.Quantity) })
                .ToListAsync();

            var result = checkInData
                .Select(ci => (
                    ci.ProductName,
                    ci.CheckInQty,
                    checkOutData.FirstOrDefault(co => co.ProductName == ci.ProductName)?.CheckOutQty ?? 0
                ))
                .Union(checkOutData
                    .Where(co => !checkInData.Any(ci => ci.ProductName == co.ProductName))
                    .Select(co => (co.ProductName, 0, co.CheckOutQty)))
                .ToList();

            return result;
        }

        public async Task<List<(string EmployeeName, int TotalTransactions, int CheckIns, int CheckOuts)>> GetEmployeeActivitySummaryAsync()
        {
            var checkInByEmployee = await _context.CheckIns
                .Include(c => c.Employee)
                .Where(c => c.Employee != null)
                .GroupBy(c => c.Employee.Name)
                .Select(g => new { EmployeeName = g.Key, CheckInCount = g.Count(), CheckInQty = g.Sum(c => c.Quantity) })
                .ToListAsync();

            var checkOutByEmployee = await _context.CheckOuts
                .Include(c => c.Employee)
                .Where(c => c.Employee != null)
                .GroupBy(c => c.Employee.Name)
                .Select(g => new { EmployeeName = g.Key, CheckOutCount = g.Count(), CheckOutQty = g.Sum(c => c.Quantity) })
                .ToListAsync();

            var allEmployees = checkInByEmployee.Select(c => c.EmployeeName)
                .Union(checkOutByEmployee.Select(c => c.EmployeeName))
                .ToList();

            var result = allEmployees
                .Select(empName => (
                    empName,
                    TotalTransactions: (checkInByEmployee.FirstOrDefault(c => c.EmployeeName == empName)?.CheckInCount ?? 0) +
                                      (checkOutByEmployee.FirstOrDefault(c => c.EmployeeName == empName)?.CheckOutCount ?? 0),
                    CheckIns: checkInByEmployee.FirstOrDefault(c => c.EmployeeName == empName)?.CheckInCount ?? 0,
                    CheckOuts: checkOutByEmployee.FirstOrDefault(c => c.EmployeeName == empName)?.CheckOutCount ?? 0
                ))
                .ToList();

            return result;
        }

        public async Task<List<(string RackName, int Capacity, int Occupied)>> GetRackUtilizationSummaryAsync()
        {
            var result = await _context.Racks
                .Where(r => !r.IsDeleted)
                .Select(r => new ValueTuple<string, int, int>(
                    r.RackCode,
                    r.Capacity,
                    r.Occupied
                ))
                .ToListAsync();

            return result;
        }

        public async Task<List<(string WarehouseName, int TotalProducts, int TotalOccupied, int TotalAvailable)>> GetWarehouseSummaryAsync()
        {
            var result = await _context.Warehouses
                .Where(w => !w.IsDeleted)
                .Select(w => new
                {
                    w.Name,
                    TotalProducts = w.Racks
                        .Where(r => !r.IsDeleted)
                        .SelectMany(r => r.WipInventories.Where(wi => !wi.IsDeleted))
                        .Select(wi => wi.ProductId)
                        .Distinct()
                        .Count(),
                    TotalOccupied = w.Racks
                        .Where(r => !r.IsDeleted)
                        .Sum(r => r.Occupied),
                    TotalCapacity = w.Racks
                        .Where(r => !r.IsDeleted)
                        .Sum(r => r.Capacity)
                })
                .ToListAsync();

            return result
                .Select(w => (
                    w.Name,
                    w.TotalProducts,
                    w.TotalOccupied,
                    TotalAvailable: w.TotalCapacity - w.TotalOccupied
                ))
                .ToList();
        }
    }
}
