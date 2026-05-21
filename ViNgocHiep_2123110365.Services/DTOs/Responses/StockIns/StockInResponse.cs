namespace ViNgocHiep_2123110365.Services.DTOs.Responses.StockIns
{
    public class StockInResponse
    {
        public int Id { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string CreatorName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}