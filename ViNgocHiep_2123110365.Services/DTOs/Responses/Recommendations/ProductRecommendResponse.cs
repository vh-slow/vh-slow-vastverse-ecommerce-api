namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Recommendations
{
    public class ProductRecommendResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public decimal MinPrice { get; set; }
        public string MainImage { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int TotalSales { get; set; }
    }
}