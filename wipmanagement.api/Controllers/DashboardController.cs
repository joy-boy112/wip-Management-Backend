using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Data;
using wipmanagement.api.DTOs;

namespace wipmanagement.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin,Supervisor,Employee")]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var totalWip = await _context.WipInventories.SumAsync(w => w.Quantity);
            var today = DateTime.UtcNow.Date;
            var checkInsToday = await _context.CheckIns.CountAsync(c => c.Timestamp >= today);
            var checkOutsToday = await _context.CheckOuts.CountAsync(c => c.Timestamp >= today);
            var currentInventory = totalWip;
            var runningShift = (await _context.Shifts.FirstOrDefaultAsync(s => s.IsActive))?.Name ?? string.Empty;
            var totalCapacity = await _context.Racks.SumAsync(r => r.Capacity);
            var occupied = await _context.Racks.SumAsync(r => r.Occupied);
            var available = totalCapacity - occupied;
            var employees = await _context.Employees.CountAsync();
            var production = 0;
            var lowStockProducts = await _context.WipInventories
                .Where(w => w.Quantity < 5)
                .Select(w => w.Product)
                .Distinct()
                .ToListAsync();

            var dto = new DashboardDto
            {
                TotalWip = totalWip,
                CheckInsToday = checkInsToday,
                CheckOutsToday = checkOutsToday,
                CurrentInventory = currentInventory,
                RunningShift = runningShift,
                AvailableSpace = available,
                OccupiedSpace = occupied,
                Production = production,
                Employees = employees,
                LowStock = lowStockProducts.Select(p => new DTOs.ProductDto { ProductId = p.ProductId, ProductCode = p.ProductCode, Name = p.Name, Description = p.Description }).ToList()
            };

            return Ok(dto);
        }
    }
}
