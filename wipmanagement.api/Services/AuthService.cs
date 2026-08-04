using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using wipmanagement.api.DTOs;
using wipmanagement.api.Data;
using wipmanagement.api.Models;
using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Interfaces.Services;
namespace wipmanagement.api.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        public AuthService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        public async Task<LoginResponse?> AuthenticateAsync(LoginRequest request)
        {
            var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.EmployeeCode == request.EmployeeCode);
            if (employee == null) return null;
            var hashed = HashPassword(request.Password);
            if (employee.PasswordHash != hashed) return null;

            var jwtSettings = _configuration.GetSection("Jwt");
            var key = jwtSettings["Key"] ?? "change_this_secret_in_production";
            var issuer = jwtSettings["Issuer"] ?? "wipmanagement";
            var audience = jwtSettings["Audience"] ?? "wipmanagement_clients";
            var expiresMinutes = int.TryParse(jwtSettings["ExpiresMinutes"], out var m) ? m : 60;
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenKey = Encoding.UTF8.GetBytes(key);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, employee.EmployeeId.ToString()),
                    new Claim(ClaimTypes.Name, employee.EmployeeCode),
                    new Claim(ClaimTypes.Role, employee.Role ?? "User"),
                    new Claim("access", employee.Access ?? ""),
                    new Claim("employeeId", employee.EmployeeId.ToString()),
                    new Claim("employeeCode", employee.EmployeeCode),
                    new Claim("name", employee.Name)
                }),
                Expires = DateTime.UtcNow.AddMinutes(expiresMinutes),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tokenKey), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return new LoginResponse 
            { 
                Token = tokenHandler.WriteToken(token),
                EmployeeId = employee.EmployeeId,
                EmployeeCode = employee.EmployeeCode ?? string.Empty,
                Name = employee.Name ?? string.Empty,
                Email = employee.Email ?? string.Empty,
                Role = employee.Role ?? "User",
                Access = employee.Access ?? string.Empty
            };
        }
        public async Task<LoginResponse?> AuthenticateByEmailAsync(DTOs.LoginEmailRequest request)
        {
            var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Email == request.Email);
            if (employee == null) return null;
            var hashed = HashPassword(request.Password);
            if (employee.PasswordHash != hashed) return null;

            var jwtSettings = _configuration.GetSection("Jwt");
            var key = jwtSettings["Key"] ?? "change_this_secret_in_production";
            var issuer = jwtSettings["Issuer"] ?? "wipmanagement";
            var audience = jwtSettings["Audience"] ?? "wipmanagement_clients";
            var expiresMinutes = int.TryParse(jwtSettings["ExpiresMinutes"], out var m) ? m : 60;

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenKey = Encoding.UTF8.GetBytes(key);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, employee.EmployeeId.ToString()),
                    new Claim(ClaimTypes.Name, employee.EmployeeCode),
                    new Claim(ClaimTypes.Role, employee.Role ?? "User"),
                    new Claim("access", employee.Access ?? ""),
                    new Claim("employeeId", employee.EmployeeId.ToString()),
                    new Claim("employeeCode", employee.EmployeeCode),
                    new Claim("name", employee.Name)
                }),
                Expires = DateTime.UtcNow.AddMinutes(expiresMinutes),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tokenKey), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return new LoginResponse 
            { 
                Token = tokenHandler.WriteToken(token),
                EmployeeId = employee.EmployeeId,
                EmployeeCode = employee.EmployeeCode ?? string.Empty,
                Name = employee.Name ?? string.Empty,
                Email = employee.Email ?? string.Empty,
                Role = employee.Role ?? "User",
                Access = employee.Access ?? string.Empty
            };
        }
        private static string HashPassword(string password)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
