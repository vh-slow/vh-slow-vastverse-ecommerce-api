namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Products
{
    public class ProductResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string? MainImage { get; set; }
        public int Status { get; set; }
        public List<VariantResponseDto> Variants { get; set; } = new List<VariantResponseDto>();
    }

    public class VariantResponseDto
    {
        public int Id { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string VariantName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        public string ImageUrl { get; set; }
    }
}