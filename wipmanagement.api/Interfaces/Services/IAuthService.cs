using wipmanagement.api.DTOs;

namespace wipmanagement.api.Interfaces.Services
{
    public interface IAuthService
    {
        Task<LoginResponse?> AuthenticateAsync(LoginRequest request);
        Task<LoginResponse?> AuthenticateByEmailAsync(DTOs.LoginEmailRequest request);
    }
}
