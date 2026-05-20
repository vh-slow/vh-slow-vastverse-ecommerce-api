using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Cart;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Client
{
    [Route("api/cart")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyCart()
        {
            var result = await _cartService.GetMyCartAsync();
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
        {
            var result = await _cartService.AddToCartAsync(request);
            return Ok(new { StatusCode = 200, Message = "Đã thêm vào giỏ hàng", Data = result });
        }

        [HttpPatch("items/{id}")]
        public async Task<IActionResult> UpdateCartItem(int id, [FromBody] UpdateCartItemRequest request)
        {
            var result = await _cartService.UpdateCartItemAsync(id, request);
            return Ok(new { StatusCode = 200, Message = "Cập nhật giỏ hàng thành công", Data = result });
        }

        [HttpPost("merge")]
        public async Task<IActionResult> MergeCart([FromBody] List<AddToCartRequest> guestItems)
        {
            var result = await _cartService.MergeCartAsync(guestItems);
            return Ok(new { StatusCode = 200, Message = "Đồng bộ giỏ hàng thành công", Data = result });
        }

        [HttpDelete("items/{id}")]
        public async Task<IActionResult> RemoveFromCart(int id)
        {
            await _cartService.RemoveFromCartAsync(id);
            return Ok(new { StatusCode = 200, Message = "Đã xóa khỏi giỏ hàng" });
        }

        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            await _cartService.ClearMyCartAsync();
            return Ok(new { StatusCode = 200, Message = "Đã dọn sạch giỏ hàng" });
        }
    }
}