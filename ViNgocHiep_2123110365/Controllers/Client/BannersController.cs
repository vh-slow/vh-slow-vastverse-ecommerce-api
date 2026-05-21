using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Client
{
    [Route("api/banners")]
    [ApiController]
    [AllowAnonymous]
    public class BannersController : ControllerBase
    {
        private readonly IBannerService _bannerService;

        public BannersController(IBannerService bannerService)
        {
            _bannerService = bannerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetActiveBanners([FromQuery] BannerPlacement placement)
        {
            var result = await _bannerService.GetActiveBannersForClientAsync(placement);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }
    }
}