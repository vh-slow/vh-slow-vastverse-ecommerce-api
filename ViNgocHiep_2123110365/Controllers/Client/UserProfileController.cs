using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Data.Interfaces;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Users;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Client
{
    [Route("api/profile")]
    [ApiController]
    [Authorize]
    public class UserProfileController : ControllerBase
    {
        private readonly IUserProfileService _profileService;
        private readonly ICurrentUserService _currentUserService;

        public UserProfileController(IUserProfileService profileService, ICurrentUserService currentUserService)
        {
            _profileService = profileService;
            _currentUserService = currentUserService;
        }

        private System.Guid GetUserId() => _currentUserService.UserId ?? throw new UnauthorizedException("Phiên đăng nhập hết hạn.");

        [HttpGet]
        public async Task<IActionResult> GetMyProfile()
        {
            var result = await _profileService.GetMyProfileAsync(GetUserId());
            return Ok(new { StatusCode = 200, Message = "Lấy thông tin tài khoản thành công", Data = result });
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromForm] UpdateProfileRequest request)
        {
            await _profileService.UpdateProfileAsync(GetUserId(), request);
            return Ok(new { StatusCode = 200, Message = "Cập nhật thông tin thành công" });
        }

        [HttpPatch("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            await _profileService.ChangePasswordAsync(GetUserId(), request);
            return Ok(new { StatusCode = 200, Message = "Đổi mật khẩu thành công" });
        }

        [HttpGet("addresses")]
        public async Task<IActionResult> GetMyAddresses()
        {
            var result = await _profileService.GetMyAddressesAsync(GetUserId());
            return Ok(new { StatusCode = 200, Message = "Lấy danh sách địa chỉ thành công", Data = result });
        }

        [HttpGet("addresses/{id}")]
        public async Task<IActionResult> GetAddressDetail(int id)
        {
            var result = await _profileService.GetAddressDetailAsync(GetUserId(), id);
            return Ok(new { StatusCode = 200, Message = "Lấy chi tiết địa chỉ thành công", Data = result });
        }

        [HttpPost("addresses")]
        public async Task<IActionResult> AddAddress([FromBody] UserAddressRequest request)
        {
            var result = await _profileService.AddAddressAsync(GetUserId(), request);
            return Ok(new { StatusCode = 200, Message = "Thêm địa chỉ nhận hàng thành công", Data = result });
        }

        [HttpPut("addresses/{id}")]
        public async Task<IActionResult> UpdateAddress(int id, [FromBody] UserAddressRequest request)
        {
            await _profileService.UpdateAddressAsync(GetUserId(), id, request);
            return Ok(new { StatusCode = 200, Message = "Cập nhật địa chỉ thành công" });
        }

        [HttpPatch("addresses/{id}/set-default")]
        public async Task<IActionResult> SetDefaultAddress(int id)
        {
            await _profileService.SetDefaultAddressAsync(GetUserId(), id);
            return Ok(new { StatusCode = 200, Message = "Đã đặt làm địa chỉ mặc định" });
        }

        [HttpDelete("addresses/{id}")]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            await _profileService.DeleteAddressAsync(GetUserId(), id);
            return Ok(new { StatusCode = 200, Message = "Xóa địa chỉ thành công" });
        }
    }
}