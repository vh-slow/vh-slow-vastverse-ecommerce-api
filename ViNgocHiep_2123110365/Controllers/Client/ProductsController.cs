using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Data.Interfaces;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Products;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Client
{
    [Route("api/products")]
    [ApiController]
    [AllowAnonymous]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ICurrentUserService _currentUserService;

        public ProductsController(IProductService productService, ICurrentUserService currentUserService)
        {
            _productService = productService;
            _currentUserService = currentUserService;
        }

        [HttpGet("suggestions")]
        public async Task<IActionResult> GetSearchSuggestions([FromQuery] string q, [FromQuery] int limit = 5)
        {
            var suggestions = await _productService.GetSearchSuggestionsAsync(q, limit);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = suggestions });
        }

        [HttpGet("price-range")]
        public async Task<IActionResult> GetPriceRange([FromQuery] ClientProductFilter filter)
        {
            var result = await _productService.GetProductPriceRangeAsync(filter);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] ClientProductFilter filter)
        {
            var userId = _currentUserService.UserId;
            var result = await _productService.GetProductsForClientAsync(filter, userId);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("{slug}")]
        public async Task<IActionResult> GetProductDetailForClient(string slug)
        {
            var result = await _productService.GetProductDetailForClientAsync(slug);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }
    }
}