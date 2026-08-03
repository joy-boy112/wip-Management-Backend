using System.Collections.Generic;
using System.Threading.Tasks;
using wipmanagement.api.Models;

namespace wipmanagement.api.Interfaces.Repositories
{
    public interface ICheckoutRequestRepository : IRepository<CheckoutRequest>
    {
        Task<IEnumerable<CheckoutRequest>> GetPendingAsync();
        Task<CheckoutRequest> GetByIdAsync(int id);
    }
}
