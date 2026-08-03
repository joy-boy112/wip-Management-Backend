using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Data;
using wipmanagement.api.DTOs;
using wipmanagement.api.Interfaces.Repositories;
using wipmanagement.api.Interfaces.Services;
using wipmanagement.api.Models;

namespace wipmanagement.api.Services
{
    public class PredictionService : IPredictionService
    {
        private readonly IPredictionRepository _repo;
        private readonly ApplicationDbContext _context;


        public PredictionService(IPredictionRepository repo, ApplicationDbContext context)
        {
            _repo = repo;
            _context = context;
        }

        public async Task<PredictionResponseDto> CreateAsync(PredictionCreateDto dto)
        {
            // Basic stub: persist the provided prediction
            var p = new Prediction { ProductId = dto.ProductId, PredictedDate = dto.PredictedDate, PredictedDemand = dto.PredictedDemand };
            await _repo.AddAsync(p);
            await _repo.SaveChangesAsync();
            return new PredictionResponseDto
            {
                PredictionId = p.PredictionId,
                ProductId = p.ProductId,
                PredictedDate = p.PredictedDate,
                PredictedDemand = p.PredictedDemand
            };
        }

        public async Task<IEnumerable<PredictionResponseDto>> GetByProductAsync(int productId)
        {
            var list = await _repo.GetByProductAsync(productId);
            return list.Select(p => new PredictionResponseDto
            {
                PredictionId = p.PredictionId,
                ProductId = p.ProductId,
                PredictedDate = p.PredictedDate,
                PredictedDemand = p.PredictedDemand
            });
        }

        public async Task<object> GetDashboardAsync()
        {
            var currentStock = await _context.Products.SumAsync(p => p.Quantity);

            const int reorderLevel = 50;

            var totalCapacity = await _context.Racks.SumAsync(r => r.Capacity);
            var occupied = await _context.Racks.SumAsync(r => r.Occupied);
            var available = totalCapacity - occupied;
            var utilization = totalCapacity == 0 ? 0
               : Math.Round((double)occupied / totalCapacity * 100, 2);

            var rackUtilization = await _context.Racks
                .Select(r => new
                {
                    reck = r.RackCode,
                    usage = r.Capacity == 0 ? 0 :
             Math.Round((double)r.Occupied / r.Capacity * 100, 2)
                })


        .ToListAsync();

            var productsToReorder = await _context.Products
            .Where(p => p.Quantity <= reorderLevel)
            .Select(p => p.Name)
            .Take(3)
            .ToListAsync();

            var frequentlyUsedProducts = await _context.CheckOuts
                    .Include(c => c.WipInventory)
                    .ThenInclude(w => w.Product)
                .GroupBy(c => c.WipInventory.Product.Name)
                .OrderByDescending(g => g.Count())
                 .Select(g => g.Key)
            .Take(3)
            .ToListAsync();
            return new
            {
                lowStock = new
                {
                    currentStock,
                    reorderLevel,
                    utilization
                },
                frequentlyUsedProducts,
                wipCapacity = new
                {
                    totalCapacity,
                    occupied,
                    available,
                    utilization
                },
                rackUtilization,
                productsToReorder
            };
        }
    }
}

