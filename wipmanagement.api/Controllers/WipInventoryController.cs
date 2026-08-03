using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Data;
using wipmanagement.api.Interfaces.Services;

namespace wipmanagement.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin,Supervisor,Employee")]
    public class WipInventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;
        private readonly ApplicationDbContext _context;

        public WipInventoryController(IInventoryService inventoryService, ApplicationDbContext context)
        {
            _inventoryService = inventoryService;
            _context = context;
        }

        // GET api/wipinventory
        // Return list of WIP inventories (keeps compatibility with frontend expecting /api/wipinventory)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _inventoryService.GetAllAsync();
            return Ok(list);
        }

        // GET api/wipinventory/production
        // Return production metric used by WIP UI. Compute as check-ins today minus check-outs today.
        [HttpGet("production")]
        public async Task<IActionResult> GetProduction()
        {
            var today = DateTime.UtcNow.Date;
            var checkInsToday = await _context.CheckIns.CountAsync(c => c.Timestamp >= today);
            var checkOutsToday = await _context.CheckOuts.CountAsync(c => c.Timestamp >= today);
            var production = checkInsToday - checkOutsToday;
            if (production < 0) production = 0;
            return Ok(new { production });
        }
    }
}
