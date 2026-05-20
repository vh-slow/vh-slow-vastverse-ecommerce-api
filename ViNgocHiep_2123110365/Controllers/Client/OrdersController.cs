using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Data.Interfaces;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Orders;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Client
{
    [Route("api/orders")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ICurrentUserService _currentUserService;

        public OrdersController(IOrderService orderService, ICurrentUserService currentUserService)
        {
            _orderService = orderService;
            _currentUserService = currentUserService;
        }

        [HttpPost("checkout-summary")]
        public async Task<IActionResult> GetCheckoutSummary([FromBody] CheckoutSummaryRequest request)
        {
            var userId = _currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập.");
            var result = await _orderService.GetCheckoutSummaryAsync(request, userId);

            return Ok(new { StatusCode = 200, Message = "Lấy thông tin thanh toán thành công", Data = result });
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
        {
            var userId = _currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập.");
            var result = await _orderService.CreateOrderAsync(request, userId);

            return Ok(new { StatusCode = 200, Message = "Đặt hàng thành công", Data = result });
        }

        [HttpGet]
        public async Task<IActionResult> GetMyOrders([FromQuery] PaginationFilter filter)
        {
            var userId = _currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập.");
            var result = await _orderService.GetMyOrdersAsync(filter, userId);

            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderDetail(int id)
        {
            var userId = _currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập.");
            var result = await _orderService.GetOrderDetailAsync(id, userId);

            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var userId = _currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập.");
            await _orderService.CancelOrderAsync(id, userId);

            return Ok(new { StatusCode = 200, Message = "Hủy đơn hàng thành công và đã hoàn tồn kho." });
        }
    }
}