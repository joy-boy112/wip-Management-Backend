using wipmanagement.api.Models;

namespace wipmanagement.api.Interfaces.Repositories
{
    public interface IRackRepository : IRepository<Rack>
    {
        Task<IEnumerable<Rack>> GetAllActiveAsync();
    }
}
