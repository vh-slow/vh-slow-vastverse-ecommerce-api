namespace ViNgocHiep_2123110365.Services.DTOs.Responses.StockIns
{
    public class StockInDetailResponse : StockInResponse
    {
        public List<StockInItemResponse> Items { get; set; } = new List<StockInItemResponse>();
    }

    public class StockInItemResponse
    {
        public int ProductVariantId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int Quantity { get; set; }
        public decimal ImportPrice { get; set; }
        public decimal Subtotal => Quantity * ImportPrice;
    }
}