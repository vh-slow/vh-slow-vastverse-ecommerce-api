using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Warehouses;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Admin
{
    [Route("api/admin/warehouses")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminWarehousesController : ControllerBase
    {
        private readonly IWarehouseService _warehouseService;

        public AdminWarehousesController(IWarehouseService warehouseService)
        {
            _warehouseService = warehouseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _warehouseService.GetAllWarehousesAsync();
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _warehouseService.GetWarehouseByIdAsync(id);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] WarehouseRequest request)
        {
            var result = await _warehouseService.CreateWarehouseAsync(request);
            return Ok(new { StatusCode = 201, Message = "Thêm kho hàng thành công", Data = result });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] WarehouseRequest request)
        {
            await _warehouseService.UpdateWarehouseAsync(id, request);
            return Ok(new { StatusCode = 200, Message = "Cập nhật kho hàng thành công" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _warehouseService.DeleteWarehouseAsync(id);
            return Ok(new { StatusCode = 200, Message = "Xóa kho hàng thành công" });
        }
    }
}