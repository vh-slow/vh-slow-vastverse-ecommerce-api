using ViNgocHiep_2123110365.Services.DTOs.Requests.Auth;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IPasswordResetService
    {
        Task<bool> ProcessForgotPasswordAsync(ForgotPasswordRequest request);
        Task<bool> ResetPasswordAsync(ResetPasswordRequest request);
    }
}