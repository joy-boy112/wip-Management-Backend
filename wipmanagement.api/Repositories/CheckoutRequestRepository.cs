using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Data;
using wipmanagement.api.Interfaces.Repositories;
using wipmanagement.api.Models;

namespace wipmanagement.api.Repositories
{
    public class CheckoutRequestRepository : Repository<CheckoutRequest>, ICheckoutRequestRepository
    {
        private readonly ApplicationDbContext _context;
        public CheckoutRequestRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CheckoutRequest>> GetPendingAsync()
        {
            return await _context.CheckoutRequests.Where(r => r.Status == CheckoutRequestStatus.Pending).ToListAsync();
        }

        public async Task<CheckoutRequest> GetByIdAsync(int id)
        {
            return await _context.CheckoutRequests.Include(r => r.Inventory).FirstOrDefaultAsync(r => r.CheckoutRequestId == id);
        }
    }
}
