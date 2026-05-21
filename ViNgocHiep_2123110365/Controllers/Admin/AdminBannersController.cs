using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Banners;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Admin
{
    [Route("api/admin/banners")]
    [ApiController]
    [Authorize(Roles = "Admin,Staff")]
    public class AdminBannersController : ControllerBase
    {
        private readonly IBannerService _bannerService;

        public AdminBannersController(IBannerService bannerService)
        {
            _bannerService = bannerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] BannerFilter filter)
        {
            var result = await _bannerService.GetBannersForAdminAsync(filter);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _bannerService.GetBannerByIdAsync(id);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] BannerRequest request)
        {
            var result = await _bannerService.CreateBannerAsync(request);
            return Ok(new { StatusCode = 201, Message = "Tạo banner thành công", Data = result });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] BannerRequest request)
        {
            await _bannerService.UpdateBannerAsync(id, request);
            return Ok(new { StatusCode = 200, Message = "Cập nhật banner thành công" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _bannerService.DeleteBannerAsync(id);
            return Ok(new { StatusCode = 200, Message = "Đã chuyển banner vào thùng rác" });
        }

        [HttpPatch("{id}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            await _bannerService.RestoreBannerAsync(id);
            return Ok(new { StatusCode = 200, Message = "Khôi phục banner thành công" });
        }
    }
}