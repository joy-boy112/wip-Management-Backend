using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Data;
using wipmanagement.api.Models;

namespace wipmanagement.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PredictionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PredictionController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Predictions.ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Prediction p)
        {
            _context.Predictions.Add(p);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), null);
        }
    }
}
