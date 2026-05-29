using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Products
{
    public class ProductUpdateRequest
    {
        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Danh mục không được để trống")]
        public int CategoryId { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Trạng thái không được để trống")]
        public int Status { get; set; }

        public List<VariantUpdateDto> Variants { get; set; } = new List<VariantUpdateDto>();

        public List<int>? DeletedImageIds { get; set; } = new List<int>();
    }

    public class VariantUpdateDto
    {
        public int Id { get; set; }

        [Required]
        public string Sku { get; set; } = string.Empty;

        [Required]
        public string VariantName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public string? ImageUrl { get; set; }
    }
}