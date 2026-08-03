using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using wipmanagement.api.DTOs;
using wipmanagement.api.Interfaces.Services;

namespace wipmanagement.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _service;

        public NotificationsController(INotificationService service)
        {
            _service = service;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] NotificationCreateDto dto)
        {
            var res = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetByEmployee), new { employeeId = res.EmployeeId }, res);
        }

        [HttpGet("employee/{employeeId}")]
        [Authorize(Roles = "Admin,Supervisor,Employee")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            // Employees may only view their own notifications
            if (User.IsInRole("Employee"))
            {
                var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(idClaim, out var claimEmpId) || claimEmpId != employeeId)
                    return Forbid();
            }

            var res = await _service.GetAllForEmployeeAsync(employeeId);
            return Ok(res);
        }

        [HttpGet("employee/{employeeId}/unread")]
        [Authorize(Roles = "Admin,Supervisor,Employee")]
        public async Task<IActionResult> GetUnread(int employeeId)
        {
            if (User.IsInRole("Employee"))
            {
                var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(idClaim, out var claimEmpId) || claimEmpId != employeeId)
                    return Forbid();
            }

            var res = await _service.GetUnreadForEmployeeAsync(employeeId);
            return Ok(res);
        }

        [HttpPost("{id}/read")]
        [Authorize(Roles = "Admin,Supervisor,Employee")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            // If employee role, ensure the notification belongs to them
            if (User.IsInRole("Employee"))
            {
                var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(idClaim, out var claimEmpId)) return Forbid();

                var list = await _service.GetAllForEmployeeAsync(claimEmpId);
                if (!list.Any(n => n.NotificationId == id)) return Forbid();
            }

            var ok = await _service.MarkAsReadAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.SoftDeleteAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
