using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using wipmanagement.api.DTOs;


using wipmanagement.api.Interfaces.Services;

namespace wipmanagement.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PredictionsController : ControllerBase
    {
        private readonly IPredictionService _service;

        public PredictionsController(IPredictionService service)
        {
            _service = service;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var dashboard = await _service.GetDashboardAsync(); 
            return Ok(dashboard);
        
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] PredictionCreateDto dto)
        {
            var res = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetByProduct), new { productId = res.ProductId }, res);
        }

        [HttpGet("product/{productId}")]
        [Authorize]
        public async Task<IActionResult> GetByProduct(int productId)
        {
            var res = await _service.GetByProductAsync(productId);
            return Ok(res);
        }
    }
}
