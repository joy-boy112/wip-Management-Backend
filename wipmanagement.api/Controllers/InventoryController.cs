using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using wipmanagement.api.DTOs;
using wipmanagement.api.Interfaces.Services;
using System.Security.Claims;

namespace wipmanagement.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;
        private readonly Microsoft.Extensions.Logging.ILogger<InventoryController> _logger;

        public InventoryController(IInventoryService inventoryService, Microsoft.Extensions.Logging.ILogger<InventoryController> logger)
        {
            _inventoryService = inventoryService;
            _logger = logger;
        }

        [HttpPost("checkin")]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> CheckIn([FromBody] CheckInDto dto)
        {
            try
            {
                // validate DTO on server side and call service
                var res = await _inventoryService.CheckInAsync(dto.ProductId, dto.RackId, dto.Quantity, dto.EmployeeId);
                return Ok(res);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Bad request in CheckIn");
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Not found / invalid operation in CheckIn");
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception in CheckIn");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred." });
            }
        }

        [HttpPost("checkout")]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> CheckOut([FromBody] DTOs.CheckOutDto dto)
        {
            try
            {
                if (dto == null) return BadRequest(new { message = "Invalid request body" });
                if (dto.Quantity <= 0) return BadRequest(new { message = "Quantity must be positive" });

                var res = await _inventoryService.CheckOutAsync(dto.WipInventoryId, dto.Quantity, dto.EmployeeId);
                _logger.LogInformation("Checkout Requested via API - InventoryId: {WipInventoryId}, Quantity: {Quantity}, EmployeeId: {EmployeeId}", dto.WipInventoryId, dto.Quantity, dto.EmployeeId);
                return Ok(res);
            }
            catch (ArgumentException ex)
            {
                var msg = ex.Message;
                var idx = msg.IndexOf(" (Parameter '");
                if (idx >= 0) msg = msg.Substring(0, idx);
                return BadRequest(new { message = msg });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error in checkout endpoint");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred." });
            }
        }

        [HttpGet]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin,Supervisor,Employee")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var list = await _inventoryService.GetAllAsync();
                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception in GetAll inventories");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred while fetching inventories." });
            }
        }

        [HttpPost("checkout/approve/{checkOutId}")]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveCheckOut(int checkOutId)
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out var adminId)) return Forbid();
            try
            {
                var updatedNotif = await _inventoryService.ApproveCheckOutAsync(checkOutId, adminId);
                if (updatedNotif == null) return BadRequest(new { message = "Unable to approve checkout request." });
                return Ok(updatedNotif);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation during ApproveCheckOut");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception in ApproveCheckOut");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred while approving checkout request." });
            }
        }

        [HttpPost("checkout/reject/{checkOutId}")]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public async Task<IActionResult> RejectCheckOut(int checkOutId)
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out var adminId)) return Forbid();
            try
            {
                var updatedNotif = await _inventoryService.RejectCheckOutAsync(checkOutId, adminId);
                if (updatedNotif == null) return BadRequest(new { message = "Unable to reject checkout request." });
                return Ok(updatedNotif);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation during RejectCheckOut");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception in RejectCheckOut");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred while rejecting checkout request." });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] DTOs.WipInventoryDto dto)
        {
            var res = await _inventoryService.CreateInventoryAsync(dto.ProductId, dto.RackId, dto.Quantity);
            return CreatedAtAction(nameof(GetById), new { id = res.WipInventoryId }, res);
        }

        [HttpGet("{id}")]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin,Supervisor,Employee")]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _inventoryService.GetByIdAsync(id);
            if (res == null) return NotFound();
            return Ok(res);
        }

        [HttpPut("{id}")]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] DTOs.WipInventoryDto dto)
        {
            if (id != dto.WipInventoryId) return BadRequest();
            try
            {
                var res = await _inventoryService.UpdateInventoryAsync(id, dto.Quantity);
                return Ok(res);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _inventoryService.SoftDeleteInventoryAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
