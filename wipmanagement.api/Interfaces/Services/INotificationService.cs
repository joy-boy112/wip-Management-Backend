using System.Collections.Generic;
using System.Threading.Tasks;
using wipmanagement.api.DTOs;
using wipmanagement.api.Models;

namespace wipmanagement.api.Interfaces.Services
{
    public interface INotificationService
    {
        // Existing methods
        Task<NotificationResponseDto> CreateAsync(NotificationCreateDto dto);
        Task<IEnumerable<NotificationResponseDto>> GetAllForEmployeeAsync(int employeeId);
        Task<IEnumerable<NotificationResponseDto>> GetUnreadForEmployeeAsync(int employeeId);
        // Detailed fetch removed to avoid interface churn; controllers can query DB for enriched notification details when needed.
        Task<bool> MarkAsReadAsync(int notificationId);
        Task<bool> SoftDeleteAsync(int notificationId);

        // New methods
        Task<IEnumerable<Notification>> GetNotificationsForRoleAsync(string role, int? employeeId = null);
        Task<int> GetUnreadCountAsync(string role, int? employeeId = null);
        Task CreateNotificationAsync(Notification notification);
    }
}
