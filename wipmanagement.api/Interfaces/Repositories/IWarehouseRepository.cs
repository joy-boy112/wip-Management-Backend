using wipmanagement.api.Models;

namespace wipmanagement.api.Interfaces.Repositories
{
    public interface IWarehouseRepository : IRepository<Warehouse>
    {
        Task<IEnumerable<Warehouse>> GetAllActiveAsync();
    }
}
