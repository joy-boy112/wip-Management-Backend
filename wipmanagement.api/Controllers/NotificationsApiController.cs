using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using wipmanagement.api.Interfaces.Services;
using wipmanagement.api.Data;
using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Models;

namespace wipmanagement.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsApiController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly ApplicationDbContext _context;

        public NotificationsApiController(INotificationService notificationService, ApplicationDbContext context)
        {
            _notificationService = notificationService;
            _context = context;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Get()
        {
            try
            {
                var role = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
                int? employeeId = null;
                var idClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(idClaim, out var eid)) employeeId = eid;

                // Query notifications with proper left joins to load all related data efficiently
                var notifications = await (from n in _context.Notifications
                    where !n.IsDeleted && (n.RecipientRole == role || string.IsNullOrEmpty(n.RecipientRole))
                    where !employeeId.HasValue || n.RecipientEmployeeId == employeeId.Value || n.RecipientEmployeeId == null
                    // Left join with CheckOut
                    join co in _context.CheckOuts on n.CheckOutId equals co.CheckOutId into checkOuts
                    from co in checkOuts.DefaultIfEmpty()
                    // Left join with Employee (requester of checkout)
                    join emp in _context.Employees on co.EmployeeId equals emp.EmployeeId into employees
                    from emp in employees.DefaultIfEmpty()
                    // Left join with WipInventory
                    join wip in _context.WipInventories on co.WipInventoryId equals wip.WipInventoryId into wips
                    from wip in wips.DefaultIfEmpty()
                    // Left join with Product
                    join p in _context.Products on wip.ProductId equals p.ProductId into products
                    from p in products.DefaultIfEmpty()
                    // Left join with Rack
                    join r in _context.Racks on wip.RackId equals r.RackId into racks
                    from r in racks.DefaultIfEmpty()
                    // Left join with Warehouse
                    join w in _context.Warehouses on r.WarehouseId equals w.WarehouseId into warehouses
                    from w in warehouses.DefaultIfEmpty()
                    orderby n.Timestamp descending
                    select new wipmanagement.api.DTOs.NotificationResponseDto
                    {
                        NotificationId = n.NotificationId,
                        NotificationType = n.CheckOutId.HasValue ? "CheckoutRequest" : "General",
                        Title = n.Title,
                        Message = n.Message,
                        CheckOutId = n.CheckOutId,
                        EmployeeId = emp.EmployeeId,
                        EmployeeName = emp.Name,
                        ProductId = p.ProductId,
                        ProductCode = p.ProductCode,
                        ProductName = p.Name,
                        Quantity = co.Quantity,
                        WarehouseName = w.Name,
                        RackCode = r.RackCode,
                        Status = n.Status,
                        RecipientRole = n.RecipientRole,
                        Timestamp = n.Timestamp,
                        IsRead = n.IsRead
                    }).ToListAsync();

                return Ok(notifications);
            }
            catch (Exception ex)
            {
                try { Serilog.Log.Error(ex, "Error while loading notifications"); } catch { }
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("unreadCount")]
        [Authorize]
        public async Task<IActionResult> UnreadCount()
        {
            var role = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            int? employeeId = null;
            var idClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(idClaim, out var eid)) employeeId = eid;

            var count = await _notificationService.GetUnreadCountAsync(role, employeeId);
            return Ok(new { unread = count });
        }

        [HttpPost("markread/{id}")]
        [Authorize]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            await _notificationService.MarkAsReadAsync(id);
            return NoContent();
        }
    }
}
