using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Specifications;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Admin
{
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = "Admin,Staff")]
    public class AdminSpecificationsController : ControllerBase
    {
        private readonly ISpecificationService _specService;

        public AdminSpecificationsController(ISpecificationService specService)
        {
            _specService = specService;
        }

        [HttpGet("specifications")]
        public async Task<IActionResult> GetAllSpecs([FromQuery] PaginationFilter filter)
        {
            var result = await _specService.GetSpecificationsAsync(filter);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("specifications/{id}")]
        public async Task<IActionResult> GetSpecById(int id)
        {
            var result = await _specService.GetSpecificationByIdAsync(id);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpPost("specifications")]
        public async Task<IActionResult> CreateSpec([FromBody] SpecificationRequest request)
        {
            var result = await _specService.CreateSpecificationAsync(request);
            return Ok(new { StatusCode = 201, Message = "Thêm thông số thành công", Data = result });
        }

        [HttpPut("specifications/{id}")]
        public async Task<IActionResult> UpdateSpec(int id, [FromBody] SpecificationRequest request)
        {
            await _specService.UpdateSpecificationAsync(id, request);
            return Ok(new { StatusCode = 200, Message = "Cập nhật thông số thành công" });
        }

        [HttpDelete("specifications/{id}")]
        public async Task<IActionResult> DeleteSpec(int id)
        {
            await _specService.DeleteSpecificationAsync(id);
            return Ok(new { StatusCode = 200, Message = "Xóa thông số thành công" });
        }

        [HttpGet("products/{productId}/specifications")]
        public async Task<IActionResult> GetProductSpecs(int productId)
        {
            var result = await _specService.GetSpecsByProductIdAsync(productId);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpPut("products/{productId}/specifications")]
        public async Task<IActionResult> UpdateProductSpecs(int productId, [FromBody] List<ProductSpecRequest> requests)
        {
            await _specService.UpdateProductSpecsAsync(productId, requests);
            return Ok(new { StatusCode = 200, Message = "Đồng bộ thông số sản phẩm thành công" });
        }
    }
}