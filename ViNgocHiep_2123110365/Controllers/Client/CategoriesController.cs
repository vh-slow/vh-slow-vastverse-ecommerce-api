using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Client
{
    [Route("api/categories")]
    [ApiController]
    [AllowAnonymous]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("tree")]
        public async Task<IActionResult> GetCategoryTree()
        {
            var result = await _categoryService.GetCategoryTreeAsync();
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("children")]
        public async Task<IActionResult> GetChildCategories()
        {
            var result = await _categoryService.GetChildCategoriesAsync(null);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }
    }
}