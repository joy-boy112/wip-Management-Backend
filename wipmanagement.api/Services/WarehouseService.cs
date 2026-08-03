using wipmanagement.api.DTOs;
using wipmanagement.api.Interfaces.Repositories;
using wipmanagement.api.Interfaces.Services;
using wipmanagement.api.Models;

namespace wipmanagement.api.Services
{
    public class WarehouseService : IWarehouseService
    {
        private readonly IWarehouseRepository _warehouseRepository;

        public WarehouseService(IWarehouseRepository warehouseRepository)
        {
            _warehouseRepository = warehouseRepository;
        }

        public async Task<WarehouseDto> CreateAsync(WarehouseCreateDto dto)
        {
            var w = new Warehouse { Name = dto.Name, Location = dto.Location };
            await _warehouseRepository.AddAsync(w);
            await _warehouseRepository.SaveChangesAsync();
            return new WarehouseDto { WarehouseId = w.WarehouseId, Name = w.Name, Location = w.Location };
        }

        public async Task<IEnumerable<WarehouseDto>> GetAllAsync()
        {
            var list = await _warehouseRepository.GetAllActiveAsync();
            return list.Select(w => new WarehouseDto { WarehouseId = w.WarehouseId, Name = w.Name, Location = w.Location });
        }

        public async Task<WarehouseDto?> GetByIdAsync(int id)
        {
            var w = await _warehouseRepository.GetByIdAsync(id);
            if (w == null || w.IsDeleted) return null;
            return new WarehouseDto { WarehouseId = w.WarehouseId, Name = w.Name, Location = w.Location };
        }

        public async Task<WarehouseDto> UpdateAsync(WarehouseUpdateDto dto)
        {
            var w = await _warehouseRepository.GetByIdAsync(dto.WarehouseId);
            if (w == null) throw new InvalidOperationException("Warehouse not found");
            w.Name = dto.Name;
            w.Location = dto.Location;
            _warehouseRepository.Update(w);
            await _warehouseRepository.SaveChangesAsync();
            return new WarehouseDto { WarehouseId = w.WarehouseId, Name = w.Name, Location = w.Location };
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var w = await _warehouseRepository.GetByIdAsync(id);
            if (w == null) return false;
            w.IsDeleted = true;
            _warehouseRepository.Update(w);
            await _warehouseRepository.SaveChangesAsync();
            return true;
        }
    }
}
