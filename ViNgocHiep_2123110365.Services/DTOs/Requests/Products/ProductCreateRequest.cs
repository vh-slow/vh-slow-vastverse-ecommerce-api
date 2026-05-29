using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Products
{
    public class ProductCreateRequest
    {
        [Required(ErrorMessage = "Danh mục không được để trống")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Trạng thái không được để trống")]
        public int Status { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Sản phẩm phải có ít nhất 1 biến thể (SKU)")]
        public List<VariantCreateDto> Variants { get; set; } = new List<VariantCreateDto>();
    }

    public class VariantCreateDto
    {
        [Required]
        public string Sku { get; set; } = string.Empty;

        [Required]
        public string VariantName { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Giá không hợp lệ")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Tồn kho không hợp lệ")]
        public int InitialStock { get; set; }

        public string? ImageUrl { get; set; }
    }
}