using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Data;
using wipmanagement.api.DTOs;
using wipmanagement.api.Models;

namespace wipmanagement.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WarehouseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WarehouseController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] WarehouseDto dto)
        {
            var w = new Warehouse { Name = dto.Name, Location = dto.Location };
            _context.Warehouses.Add(w);
            await _context.SaveChangesAsync();
            dto.WarehouseId = w.WarehouseId;
            return CreatedAtAction(nameof(GetById), new { id = w.WarehouseId }, dto);
        }

        [HttpGet("{id}")]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin,Supervisor,Employee")]
        public async Task<IActionResult> GetById(int id)
        {
            var w = await _context.Warehouses.FindAsync(id);
            if (w == null) return NotFound();
            return Ok(new WarehouseDto { WarehouseId = w.WarehouseId, Name = w.Name, Location = w.Location });
        }

        [HttpGet]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin,Supervisor,Employee")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Warehouses.Select(w => new WarehouseDto { WarehouseId = w.WarehouseId, Name = w.Name, Location = w.Location }).ToListAsync();
            return Ok(list);
        }
    }
}
