using wipmanagement.api.Models;

namespace wipmanagement.api.Interfaces.Repositories
{
    public interface INotificationRepository : IRepository<Notification>
    {
        Task<IEnumerable<Notification>> GetUnreadForEmployeeAsync(int employeeId);
    }
}
