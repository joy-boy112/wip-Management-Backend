using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Data;
using wipmanagement.api.Interfaces.Repositories;
using wipmanagement.api.Models;

namespace wipmanagement.api.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Product?> GetByCodeAsync(string productCode)
        {
            return await _dbSet.FirstOrDefaultAsync(p => p.ProductCode == productCode);
        }

        public async Task<bool> ExistsByCodeAsync(string productCode)
        {
            return await _dbSet.AnyAsync(p => p.ProductCode == productCode);
        }

        public async Task<IEnumerable<Product>> GetAllActiveAsync()
        {
            return await _dbSet.Where(p => !p.IsDeleted).ToListAsync();
        }
    }
} 
