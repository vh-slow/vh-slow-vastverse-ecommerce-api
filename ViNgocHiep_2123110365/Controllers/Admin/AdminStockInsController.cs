using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Data.Interfaces;
using ViNgocHiep_2123110365.Services.DTOs.Requests.StockIns;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Admin
{
    [Route("api/admin/stock-ins")]
    [ApiController]
    [Authorize(Roles = "Admin,Staff")]
    public class AdminStockInsController : ControllerBase
    {
        private readonly IStockInService _stockInService;
        private readonly ICurrentUserService _currentUserService;

        public AdminStockInsController(IStockInService stockInService, ICurrentUserService currentUserService)
        {
            _stockInService = stockInService;
            _currentUserService = currentUserService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStockIns([FromQuery] AdminStockInFilter filter)
        {
            var result = await _stockInService.GetStockInsAsync(filter);
            return Ok(new { StatusCode = 200, Message = "Lấy danh sách phiếu nhập thành công", Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStockInDetail(int id)
        {
            var result = await _stockInService.GetStockInDetailAsync(id);
            return Ok(new { StatusCode = 200, Message = "Lấy chi tiết phiếu nhập thành công", Data = result });
        }

        [HttpPost]
        public async Task<IActionResult> CreateStockIn([FromBody] CreateStockInRequest request)
        {
            var adminId = _currentUserService.UserId ?? throw new UnauthorizedException("Phiên đăng nhập hết hạn.");

            var result = await _stockInService.CreateStockInAsync(request, adminId);

            return CreatedAtAction(
                nameof(GetStockInDetail),
                new { id = result.Id },
                new { StatusCode = 201, Message = "Tạo phiếu nhập kho và cộng tồn kho thành công", Data = result }
            );
        }
    }
}