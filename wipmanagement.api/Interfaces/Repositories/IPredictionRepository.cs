using wipmanagement.api.Models;

namespace wipmanagement.api.Interfaces.Repositories
{
    public interface IPredictionRepository : IRepository<Prediction>
    {
        Task<IEnumerable<Prediction>> GetByProductAsync(int productId);
    }
}
