using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Data;
using wipmanagement.api.Interfaces.Services;
using wipmanagement.api.DTOs;

namespace wipmanagement.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CheckOutRequestsController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;
        private readonly ApplicationDbContext _context;

        public CheckOutRequestsController(IInventoryService inventoryService, ApplicationDbContext context)
        {
            _inventoryService = inventoryService;
            _context = context;
        }

        [HttpPost("{id}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id, [FromQuery] int adminEmployeeId)
        {
            try
            {
                await _inventoryService.ApproveCheckOutAsync(id, adminEmployeeId);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred approving checkout request." });
            }
        }

        [HttpPost("{id}/reject")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reject(int id, [FromQuery] int adminEmployeeId)
        {
            try
            {
                await _inventoryService.RejectCheckOutAsync(id, adminEmployeeId);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred rejecting checkout request." });
            }
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPending()
        {
            var list = await _context.CheckOuts
                .Where(c => c.Status == "Pending")
                .Include(c => c.Employee)
                .Include(c => c.WipInventory).ThenInclude(w => w.Product)
                .ToListAsync();

            var dtoList = list.Select(c => new CheckOutDto
            {
                CheckOutId = c.CheckOutId,
                WipInventoryId = c.WipInventoryId,
                Quantity = c.Quantity,
                Timestamp = c.Timestamp,
                EmployeeId = c.EmployeeId
            });

            return Ok(dtoList);
        }

        [HttpGet("employee/{employeeId}")]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin,Supervisor,Employee")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            // Employees may only view their own request history
            if (User.IsInRole("Employee"))
            {
                var idClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(idClaim, out var claimEmpId) || claimEmpId != employeeId)
                    return Forbid();
            }

            var list = await _context.CheckOuts
                .Where(c => c.EmployeeId == employeeId)
                .Include(c => c.WipInventory).ThenInclude(w => w.Product)
                .ToListAsync();

            var dtoList = list.Select(c => new CheckOutDto
            {
                CheckOutId = c.CheckOutId,
                WipInventoryId = c.WipInventoryId,
                Quantity = c.Quantity,
                Timestamp = c.Timestamp,
                EmployeeId = c.EmployeeId
            });

            return Ok(dtoList);
        }
    }
}



