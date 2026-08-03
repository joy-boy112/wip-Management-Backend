using wipmanagement.api.DTOs;

namespace wipmanagement.api.Interfaces.Services
{
    public interface IPredictionService
    {
        Task<PredictionResponseDto> CreateAsync(PredictionCreateDto dto);
        Task<IEnumerable<PredictionResponseDto>> GetByProductAsync(int productId);
        Task<object> GetDashboardAsync();
    }
}
