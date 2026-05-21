using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Auth;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request);

            return Ok(new
            {
                StatusCode = 200,
                Message = "Đăng ký tài khoản thành công",
                Data = result
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);

            return Ok(new
            {
                StatusCode = 200,
                Message = "Đăng nhập thành công",
                Data = result
            });
        }

        [HttpPost("forgot-password")]
        [EnableRateLimiting("EmailSpamPolicy")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            await _authService.ProcessForgotPasswordAsync(request);
            return Ok(new { StatusCode = 200, Message = "Nếu email hợp lệ, mã OTP sẽ được gửi đến hộp thư của bạn." });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            await _authService.ResetPasswordAsync(request);
            return Ok(new { StatusCode = 200, Message = "Đặt lại mật khẩu thành công. Vui lòng đăng nhập lại." });
        }
    }
}