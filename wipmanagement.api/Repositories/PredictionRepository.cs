using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Data;
using wipmanagement.api.Interfaces.Repositories;
using wipmanagement.api.Models;

namespace wipmanagement.api.Repositories
{
    public class PredictionRepository : Repository<Prediction>, IPredictionRepository
    {
        public PredictionRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Prediction>> GetByProductAsync(int productId)
        {
            return await _dbSet.Where(p => p.ProductId == productId).ToListAsync();
        }
    }
}
