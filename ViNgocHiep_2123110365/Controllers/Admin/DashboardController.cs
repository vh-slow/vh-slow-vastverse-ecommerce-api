using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Dashboard;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Admin
{
    [Route("api/admin/dashboard")]
    [ApiController]
    [Authorize(Roles = "Admin,Staff")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public AdminDashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        private bool IsAdmin => User.IsInRole("Admin");

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary([FromQuery] DashboardFilter filter)
        {
            var result = await _dashboardService.GetSummaryAsync(filter, IsAdmin);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("revenue-chart")]
        public async Task<IActionResult> GetRevenueChart([FromQuery] DashboardFilter filter)
        {
            var result = await _dashboardService.GetRevenueChartAsync(filter, IsAdmin);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("order-status-chart")]
        public async Task<IActionResult> GetOrderStatusChart([FromQuery] DashboardFilter filter)
        {
            var result = await _dashboardService.GetOrderStatusChartAsync(filter);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("top-products")]
        public async Task<IActionResult> GetTopProducts([FromQuery] DashboardFilter filter, [FromQuery] int limit = 5)
        {
            var result = await _dashboardService.GetTopProductsAsync(filter, limit, IsAdmin);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("recent-activities")]
        public async Task<IActionResult> GetRecentActivities()
        {
            var result = await _dashboardService.GetRecentActivitiesAsync();
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }
    }
}