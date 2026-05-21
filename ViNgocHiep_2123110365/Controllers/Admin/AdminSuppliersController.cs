using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Suppliers;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Admin
{
    [Route("api/admin/suppliers")]
    [ApiController]
    [Authorize(Roles = "Admin,Staff")]
    public class AdminSuppliersController : ControllerBase
    {
        private readonly ISupplierService _supplierService;

        public AdminSuppliersController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] SupplierFilter filter)
        {
            var result = await _supplierService.GetSuppliersAsync(filter);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _supplierService.GetSupplierByIdAsync(id);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] SupplierRequest request)
        {
            var result = await _supplierService.CreateSupplierAsync(request);
            return Ok(new { StatusCode = 201, Message = "Thêm nhà cung cấp thành công", Data = result });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] SupplierRequest request)
        {
            await _supplierService.UpdateSupplierAsync(id, request);
            return Ok(new { StatusCode = 200, Message = "Cập nhật nhà cung cấp thành công" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _supplierService.DeleteSupplierAsync(id);
            return Ok(new { StatusCode = 200, Message = "Đã chuyển nhà cung cấp vào thùng rác" });
        }

        [HttpPatch("{id}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            await _supplierService.RestoreSupplierAsync(id);
            return Ok(new { StatusCode = 200, Message = "Khôi phục nhà cung cấp thành công" });
        }
    }
}