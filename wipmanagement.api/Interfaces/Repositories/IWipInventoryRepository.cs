using wipmanagement.api.Models;

namespace wipmanagement.api.Interfaces.Repositories
{
    public interface IWipInventoryRepository : IRepository<WipInventory>
    {
        Task<WipInventory?> GetByProductAndRackAsync(int productId, int rackId);
        Task<IEnumerable<WipInventory>> GetAllActiveAsync();
    }
}
