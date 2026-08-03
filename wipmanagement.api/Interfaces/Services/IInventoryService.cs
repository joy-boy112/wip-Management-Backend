using wipmanagement.api.DTOs;

namespace wipmanagement.api.Interfaces.Services
{
    public interface IInventoryService
    {
        Task<WipInventoryDto> CheckInAsync(int productId, int rackId, int quantity, int employeeId);
        Task<WipInventoryDto> CheckOutAsync(int wipInventoryId, int quantity, int employeeId);
        Task<bool> ApproveCheckOutAsync(int checkOutId, int adminEmployeeId);
        Task<bool> RejectCheckOutAsync(int checkOutId, int adminEmployeeId);
        Task<IEnumerable<WipInventoryDto>> GetAllAsync();
        Task<WipInventoryDto> CreateInventoryAsync(int productId, int rackId, int quantity);
        Task<WipInventoryDto?> GetByIdAsync(int id);
        Task<WipInventoryDto> UpdateInventoryAsync(int id, int quantity);
        Task<bool> SoftDeleteInventoryAsync(int id);
    }
}