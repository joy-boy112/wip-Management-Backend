using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Data;
using wipmanagement.api.Interfaces.Repositories;
using wipmanagement.api.Models;

namespace wipmanagement.api.Repositories
{
    public class RackRepository : Repository<Rack>, IRackRepository
    {
        public RackRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Rack>> GetAllActiveAsync()
        {
            return await _dbSet.Where(r => !r.IsDeleted).ToListAsync();
        }
    }
}
