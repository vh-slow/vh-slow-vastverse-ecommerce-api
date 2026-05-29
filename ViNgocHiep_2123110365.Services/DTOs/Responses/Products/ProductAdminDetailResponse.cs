using ViNgocHiep_2123110365.Services.DTOs.Responses.Specifications;

namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Products
{
    public class ProductAdminDetailResponse
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Status { get; set; }

        public List<ProductImageDto> Images { get; set; } = new List<ProductImageDto>();
        public List<VariantResponseDto> Variants { get; set; } = new List<VariantResponseDto>();
        public List<ProductSpecResponse> Specifications { get; set; } = new List<ProductSpecResponse>();
    }

    public class ProductImageDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsMain { get; set; }
    }
}