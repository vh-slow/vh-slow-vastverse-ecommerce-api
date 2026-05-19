using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Auth;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// register a new user
        /// </summary>
        [HttpPost("register")] // Route: POST api/auth/register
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

        /// <summary>
        /// login
        /// </summary>
        [HttpPost("login")] // Route: POST api/auth/login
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
    }
}