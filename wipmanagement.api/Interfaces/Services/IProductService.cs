using wipmanagement.api.DTOs;

namespace wipmanagement.api.Interfaces.Services
{
    public interface IProductService
    {
        Task<ProductDto> CreateAsync(ProductCreateDto dto);
        Task<ProductDto?> GetByIdAsync(int id);
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto> UpdateAsync(ProductUpdateDto dto);
        Task<bool> SoftDeleteAsync(int id);
    }
}