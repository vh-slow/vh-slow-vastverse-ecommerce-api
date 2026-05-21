using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Data.Interfaces;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Recommendations;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Client
{
    [Route("api/products")]
    [ApiController]
    [AllowAnonymous]
    public class ProductRecommendController : ControllerBase
    {
        private readonly IRecommendationService _recommendService;
        private readonly ICurrentUserService _currentUserService;

        public ProductRecommendController(IRecommendationService recommendService, ICurrentUserService currentUserService)
        {
            _recommendService = recommendService;
            _currentUserService = currentUserService;
        }

        [HttpPost("{productId}/track-view")]
        public async Task<IActionResult> TrackProductView(int productId)
        {
            var userId = _currentUserService.UserId;
            await _recommendService.RecordProductViewAsync(productId, userId);
            return Ok(new { StatusCode = 200, Message = "Ghi nhận lịch sử xem thành công" });
        }

        [HttpGet("new-arrivals")]
        public async Task<IActionResult> GetNewArrivals([FromQuery] int limit = 4)
        {
            var result = await _recommendService.GetNewArrivalsAsync(limit);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("best-sellers")]
        public async Task<IActionResult> GetBestSellers([FromQuery] int limit = 4)
        {
            var result = await _recommendService.GetBestSellersAsync(limit);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpPost("just-for-you")]
        public async Task<IActionResult> GetJustForYou([FromBody] RecommendRequest request)
        {
            var userId = _currentUserService.UserId;
            var result = await _recommendService.GetJustForYouAsync(request, userId);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }
    }
}