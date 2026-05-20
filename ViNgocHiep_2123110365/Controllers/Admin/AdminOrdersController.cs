using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Data.Interfaces;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Orders;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Admin
{
    [Route("api/admin/orders")]
    [ApiController]
    [Authorize(Roles = "Admin,Staff")]
    public class AdminOrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ICurrentUserService _currentUserService;

        public AdminOrdersController(IOrderService orderService, ICurrentUserService currentUserService)
        {
            _orderService = orderService;
            _currentUserService = currentUserService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders([FromQuery] AdminOrderFilter filter)
        {
            var result = await _orderService.GetOrdersForAdminAsync(filter);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderDetail(int id)
        {
            var result = await _orderService.GetOrderDetailForAdminAsync(id);
            return Ok(new { StatusCode = 200, Message = "Lấy chi tiết đơn hàng thành công", Data = result });
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request)
        {
            var adminId = _currentUserService.UserId ?? throw new UnauthorizedException("Phiên đăng nhập hết hạn.");
            await _orderService.UpdateOrderStatusAsync(id, request, adminId);

            return Ok(new { StatusCode = 200, Message = "Cập nhật trạng thái đơn hàng thành công" });
        }
    }
}