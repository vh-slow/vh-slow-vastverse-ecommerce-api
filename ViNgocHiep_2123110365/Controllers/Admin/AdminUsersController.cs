using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Users;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Admin
{
    [Route("api/admin/users")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : ControllerBase
    {
        private readonly IUserManagementService _userManagementService;

        public AdminUsersController(IUserManagementService userManagementService)
        {
            _userManagementService = userManagementService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] AdminUserFilter filter)
        {
            var result = await _userManagementService.GetUsersAsync(filter);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserDetail(Guid id)
        {
            var result = await _userManagementService.GetUserDetailAsync(id);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            var result = await _userManagementService.CreateUserAsync(request);
            return Ok(new { StatusCode = 200, Message = "Tạo tài khoản thành công", Data = result });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] AdminUpdateUserRequest request)
        {
            await _userManagementService.UpdateUserAsync(id, request);
            return Ok(new { StatusCode = 200, Message = "Cập nhật thông tin thành công" });
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeUserStatusRequest request)
        {
            await _userManagementService.ChangeUserStatusAsync(id, request);
            string statusMsg = request.Status == Data.Enums.UserStatus.Banned ? "Khóa" : "Mở khóa";
            return Ok(new { StatusCode = 200, Message = $"{statusMsg} tài khoản thành công" });
        }

        [HttpPut("{id}/role")]
        public async Task<IActionResult> ChangeRole(Guid id, [FromBody] ChangeUserRoleRequest request)
        {
            await _userManagementService.ChangeUserRoleAsync(id, request);
            return Ok(new { StatusCode = 200, Message = "Phân quyền tài khoản thành công" });
        }
    }
}