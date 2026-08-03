using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Data;
using wipmanagement.api.Interfaces.Repositories;
using wipmanagement.api.Models;

namespace wipmanagement.api.Repositories
{
    public class NotificationRepository : Repository<Notification>, INotificationRepository
    {
        public NotificationRepository(ApplicationDbContext context) : base(context) { }

        // expose underlying context for tests/backwards-compatibility
        public ApplicationDbContext Context => _context;

        public async Task<IEnumerable<Notification>> GetUnreadForEmployeeAsync(int employeeId)
        {
            return await _dbSet.Where(n => !n.IsDeleted && !n.IsRead && n.EmployeeId == employeeId).ToListAsync();
        }
    }
}
