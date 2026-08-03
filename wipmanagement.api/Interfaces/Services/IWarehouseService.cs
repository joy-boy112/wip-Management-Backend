using wipmanagement.api.DTOs;

namespace wipmanagement.api.Interfaces.Services
{
    public interface IWarehouseService
    {
        Task<WarehouseDto> CreateAsync(WarehouseCreateDto dto);
        Task<IEnumerable<WarehouseDto>> GetAllAsync();
        Task<WarehouseDto?> GetByIdAsync(int id);
        Task<WarehouseDto> UpdateAsync(WarehouseUpdateDto dto);
        Task<bool> SoftDeleteAsync(int id);
    }
}
