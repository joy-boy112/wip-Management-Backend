using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Data;
using wipmanagement.api.Interfaces.Repositories;
using wipmanagement.api.Models;

namespace wipmanagement.api.Repositories
{
    public class WipInventoryRepository : Repository<WipInventory>, IWipInventoryRepository
    {
        public WipInventoryRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<WipInventory?> GetByProductAndRackAsync(int productId, int rackId)
        {
            return await _dbSet.FirstOrDefaultAsync(w => w.ProductId == productId && w.RackId == rackId && !w.IsDeleted);
        }

        public async Task<IEnumerable<WipInventory>> GetAllActiveAsync()
        {
            return await _dbSet.Where(w => !w.IsDeleted).ToListAsync();
        }
    }
}
