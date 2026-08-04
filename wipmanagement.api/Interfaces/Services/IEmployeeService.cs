using wipmanagement.api.DTOs;

namespace wipmanagement.api.Interfaces.Services
{
    public interface IEmployeeService
    {
        Task<EmployeeDto> CreateAsync(EmployeeCreateDto dto);
        Task<EmployeeDto?> GetByIdAsync(int id);
        Task<EmployeeDto?> GetByCodeAsync(string code);
        Task<IEnumerable<EmployeeDto>> GetAllAsync();
        Task<EmployeeResponse> RegisterAsync(DTOs.EmployeeRegisterRequest request);
        Task<EmployeeResponse> UpdateAsync(DTOs.EmployeeUpdateDto dto);
        Task<bool> SoftDeleteAsync(int id);
        Task<EmployeeAccessDto?> GetAccessAsync(string employeeCode);
        Task<EmployeeResponse?> UpdateAccessAsync(string employeeCode, EmployeeAccessDto accessDto);
    }
}
