using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Categories;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Admin
{
    [Route("api/admin/categories")]
    [ApiController]
    [Authorize(Roles = "Admin,Staff")]
    public class AdminCategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public AdminCategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] CategoryFilter filter)
        {
            var result = await _categoryService.GetCategoriesAsync(filter);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("parents")]
        public async Task<IActionResult> GetParents([FromQuery] string? searchQuery)
        {
            var result = await _categoryService.GetParentCategoriesAsync(searchQuery);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("children")]
        public async Task<IActionResult> GetChildren([FromQuery] string? searchQuery)
        {
            var result = await _categoryService.GetChildCategoriesAsync(searchQuery);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _categoryService.GetCategoryByIdAsync(id);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CategoryRequest request)
        {
            var result = await _categoryService.CreateCategoryAsync(request);
            return Ok(new { StatusCode = 201, Message = "Tạo danh mục thành công", Data = result });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] CategoryRequest request)
        {
            await _categoryService.UpdateCategoryAsync(id, request);
            return Ok(new { StatusCode = 200, Message = "Cập nhật danh mục thành công" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _categoryService.DeleteCategoryAsync(id);
            return Ok(new { StatusCode = 200, Message = "Đã chuyển danh mục vào thùng rác" });
        }

        [HttpPatch("{id}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            await _categoryService.RestoreCategoryAsync(id);
            return Ok(new { StatusCode = 200, Message = "Khôi phục danh mục thành công" });
        }
    }
}