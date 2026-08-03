using System.Security.Cryptography;
using System.Text;
using wipmanagement.api.DTOs;
using wipmanagement.api.Interfaces.Repositories;
using wipmanagement.api.Interfaces.Services;
using wipmanagement.api.Models;

namespace wipmanagement.api.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<EmployeeResponse> UpdateAsync(DTOs.EmployeeUpdateDto dto)
        {
            var existing = await _employeeRepository.GetByIdAsync(dto.EmployeeId);
            if (existing == null) throw new InvalidOperationException("Employee not found");

            // check duplicate code
            if (existing.EmployeeCode != dto.EmployeeCode && await _employeeRepository.ExistsByCodeAsync(dto.EmployeeCode))
                throw new InvalidOperationException("EmployeeCode already exists");

            // check duplicate email
            if (existing.Email != dto.Email && await _employeeRepository.ExistsByEmailAsync(dto.Email))
                throw new InvalidOperationException("Email already exists");

            existing.EmployeeCode = dto.EmployeeCode;
            existing.Name = dto.Name;
            existing.Email = dto.Email;
            existing.Department = dto.Department;
            existing.Role = dto.Role;
            existing.Shift = dto.Shift;
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                existing.PasswordHash = HashPassword(dto.Password!);
            }

            _employeeRepository.Update(existing);
            await _employeeRepository.SaveChangesAsync();

            return new EmployeeResponse
            {
                EmployeeId = existing.EmployeeId,
                EmployeeCode = existing.EmployeeCode,
                Name = existing.Name,
                Email = existing.Email,
                Department = existing.Department,
                Role = existing.Role,
                Shift = existing.Shift,
                IsActive = existing.IsActive,
                CreatedAt = existing.CreatedAt
            };
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var existing = await _employeeRepository.GetByIdAsync(id);
            if (existing == null) return false;
            existing.IsActive = false; // mark inactive
            _employeeRepository.Update(existing);
            await _employeeRepository.SaveChangesAsync();
            return true;
        }

        public async Task<EmployeeDto> CreateAsync(EmployeeCreateDto dto)
        {
            if (await _employeeRepository.ExistsByCodeAsync(dto.EmployeeCode))
                throw new InvalidOperationException("Employee code already exists");

            var employee = new Employee
            {
                EmployeeCode = dto.EmployeeCode,
                Name = dto.Name,
                Email = dto.Email,
                Department = dto.Department,
                Role = dto.Role,
                Shift = dto.Shift,
                IsActive = true,
                PasswordHash = HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow
            };

            await _employeeRepository.AddAsync(employee);
            await _employeeRepository.SaveChangesAsync();

            return new EmployeeDto
            {
                EmployeeId = employee.EmployeeId,
                EmployeeCode = employee.EmployeeCode,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department,
                Role = employee.Role,
                Shift = employee.Shift,
                IsActive = employee.IsActive,
                CreatedAt = employee.CreatedAt
            };
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
        {
            var all = await _employeeRepository.GetAllAsync();
            return all.Select(e => new EmployeeDto
            {
                EmployeeId = e.EmployeeId,
                EmployeeCode = e.EmployeeCode,
                Name = e.Name,
                Email = e.Email,
                Department = e.Department,
                Role = e.Role,
                Shift = e.Shift,
                IsActive = e.IsActive,
                CreatedAt = e.CreatedAt
            });
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var e = await _employeeRepository.GetByIdAsync(id);
            if (e == null) return null;
            return new EmployeeDto
            {
                EmployeeId = e.EmployeeId,
                EmployeeCode = e.EmployeeCode,
                Name = e.Name,
                Email = e.Email,
                Department = e.Department,
                Role = e.Role,
                Shift = e.Shift,
                IsActive = e.IsActive,
                CreatedAt = e.CreatedAt
            };
        }

        public async Task<EmployeeDto?> GetByCodeAsync(string code)
        {
            var e = await _employeeRepository.GetByCodeAsync(code);
            if (e == null) return null;
            return new EmployeeDto
            {
                EmployeeId = e.EmployeeId,
                EmployeeCode = e.EmployeeCode,
                Name = e.Name,
                Email = e.Email,
                Department = e.Department,
                Role = e.Role,
                Shift = e.Shift,
                IsActive = e.IsActive,
                CreatedAt = e.CreatedAt
            };
        }

        public async Task<EmployeeResponse> RegisterAsync(DTOs.EmployeeRegisterRequest request)
        {
            // check duplicates
            if (await _employeeRepository.ExistsByCodeAsync(request.EmployeeCode))
                throw new InvalidOperationException("EmployeeCode already exists");

            if (await _employeeRepository.ExistsByEmailAsync(request.Email))
                throw new InvalidOperationException("Email already exists");

            var employee = new Employee
            {
                EmployeeCode = request.EmployeeCode,
                Name = request.Name,
                Email = request.Email,
                Department = request.Department,
                Role = request.Role,
                Shift = request.Shift,
                IsActive = true,
                PasswordHash = HashPassword(request.Password),
                CreatedAt = DateTime.UtcNow
            };

            await _employeeRepository.AddAsync(employee);
            await _employeeRepository.SaveChangesAsync();

            return new EmployeeResponse
            {
                EmployeeId = employee.EmployeeId,
                EmployeeCode = employee.EmployeeCode,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department,
                Role = employee.Role,
                Shift = employee.Shift,
                IsActive = employee.IsActive,
                CreatedAt = employee.CreatedAt
            };
        }

        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
