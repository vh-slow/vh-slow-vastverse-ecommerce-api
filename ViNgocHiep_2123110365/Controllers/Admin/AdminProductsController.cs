using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Products;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Helpers;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Admin
{
    [Route("api/admin/products")]
    [ApiController]
    [Authorize(Roles = "Admin,Staff")]
    public class AdminProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public AdminProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProductsForAdmin([FromQuery] AdminProductFilter filter)
        {
            var result = await _productService.GetProductsForAdminAsync(filter);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        /// <summary>
        /// create new product with variants and initial stock quantity for each variant
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductCreateRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid currentUserId))
            {
                throw new UnauthorizedException("Thao tác thất bại. Không tìm thấy thông tin xác thực danh tính người dùng.");
            }

            var result = await _productService.CreateProductAsync(request, currentUserId);

            return Ok(new
            {
                StatusCode = 200,
                Message = "Thêm mới sản phẩm và khởi tạo tồn kho thành công",
                Data = result
            });
        }

        [HttpPost("upload-temp-variant")]
        public async Task<IActionResult> UploadTempVariantImage([FromForm] UploadTempVariantImageRequest request)
        {
            if (request.File == null || request.File.Length == 0)
            {
                return BadRequest(new { StatusCode = 400, Message = "Tập tin hình ảnh không hợp lệ." });
            }

            string? imageUrl = await FileHelper.UploadFileAsync(request.File, "variants");

            if (string.IsNullOrEmpty(imageUrl))
            {
                return StatusCode(500, new { StatusCode = 500, Message = "Đã xảy ra lỗi trong quá trình lưu trữ hình ảnh lên máy chủ." });
            }

            return Ok(new
            {
                StatusCode = 200,
                Message = "Tải lên hình ảnh tạm thời thành công",
                Data = new
                {
                    TempId = request.TempId,
                    Url = imageUrl
                }
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductDetail(int id)
        {
            var result = await _productService.GetProductByIdAsync(id);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductUpdateRequest request)
        {
            await _productService.UpdateProductAsync(id, request);
            return Ok(new { StatusCode = 200, Message = "Cập nhật sản phẩm thành công" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            await _productService.DeleteProductAsync(id);
            return Ok(new { StatusCode = 200, Message = "Xóa sản phẩm thành công" });
        }

        [HttpPut("{id}/restore")]
        public async Task<IActionResult> RestoreProduct(int id)
        {
            await _productService.RestoreProductAsync(id);
            return Ok(new { StatusCode = 200, Message = "Khôi phục sản phẩm thành công" });
        }

        /// <summary>
        /// API Upload file
        /// </summary>
        [HttpPost("{id}/images")]
        public async Task<IActionResult> UploadImages(int id, [FromForm] List<IFormFile> images)
        {
            var imageUrls = await _productService.UploadProductImagesAsync(id, images);

            return Ok(new
            {
                StatusCode = 200,
                Message = $"Tải lên thành công {imageUrls.Count} hình ảnh",
                Data = imageUrls
            });
        }

        [HttpGet("variants/{variantId}/inventory-logs")]
        public async Task<IActionResult> GetVariantInventoryLogs(
            int variantId,
            [FromQuery] PaginationFilter filter,
            [FromServices] IInventoryService inventoryService)
        {
            var result = await inventoryService.GetVariantInventoryLogsAsync(variantId, filter);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }
    }
}