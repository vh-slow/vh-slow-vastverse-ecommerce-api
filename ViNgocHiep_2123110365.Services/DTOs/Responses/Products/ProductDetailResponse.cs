using ViNgocHiep_2123110365.Services.DTOs.Responses.Specifications;

namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Products
{
    public class ProductDetailResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public List<string> Images { get; set; } = new List<string>();

        public List<VariantResponseDto> Variants { get; set; } = new List<VariantResponseDto>();

        public List<ProductSpecResponse> Specifications { get; set; } = new List<ProductSpecResponse>();
    }
}