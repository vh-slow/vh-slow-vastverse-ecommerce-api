using ViNgocHiep_2123110365.Services.DTOs.Requests.Auth;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Auth;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<bool> ProcessForgotPasswordAsync(ForgotPasswordRequest request);
        Task<bool> ResetPasswordAsync(ResetPasswordRequest request);
    }
}