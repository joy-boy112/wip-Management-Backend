using wipmanagement.api.Models;

namespace wipmanagement.api.Interfaces.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<Product?> GetByCodeAsync(string productId);
        Task<bool> ExistsByCodeAsync(string productId);
        Task<IEnumerable<Product>> GetAllActiveAsync();
    }
}