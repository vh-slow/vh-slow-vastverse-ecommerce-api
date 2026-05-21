using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Auth;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Client
{
    [Route("api/auth")]
    [ApiController]
    [AllowAnonymous]
    public class PasswordResetController : ControllerBase
    {
        private readonly IPasswordResetService _passwordResetService;

        public PasswordResetController(IPasswordResetService passwordResetService)
        {
            _passwordResetService = passwordResetService;
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            await _passwordResetService.ProcessForgotPasswordAsync(request);
            return Ok(new { StatusCode = 200, Message = "Nếu email hợp lệ, mã OTP sẽ được gửi đến hộp thư của bạn." });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            await _passwordResetService.ResetPasswordAsync(request);
            return Ok(new { StatusCode = 200, Message = "Đặt lại mật khẩu thành công. Vui lòng đăng nhập lại." });
        }
    }
}